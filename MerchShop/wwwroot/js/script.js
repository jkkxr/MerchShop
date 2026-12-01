const API = {
    products: '/api/product',
    orders: '/api/orders'
};

let currentOrderId = null;
let currentOrderStatus = null;
let toastTimer = null;

function showToast(message, type = 'ok') {
    const el = document.getElementById('toast');
    el.textContent = message;
    el.className = `toast show ${type}`;
    clearTimeout(toastTimer);
    toastTimer = setTimeout(() => {
        el.className = 'toast';
    }, 3500);
}

function formatMoney(val) {
    const num = Number(val ?? 0);
    return `${num.toFixed(2)} грн`;
}

function setOrderId(id) {
    currentOrderId = id;
    document.getElementById('activeOrderId').textContent = id ?? '—';
    document.getElementById('orderIdInput').value = id ?? '';
    if (id) {
        localStorage.setItem('merchshop_order_id', String(id));
    } else {
        localStorage.removeItem('merchshop_order_id');
    }
}

async function extractErrorMessage(res, fallback) {
    try {
        const text = await res.text();
        if (!text) return fallback;
        const parsed = JSON.parse(text);
        if (typeof parsed === 'string') return parsed;
        if (Array.isArray(parsed)) {
            const joined = parsed.map(e => e.errorMessage || e.ErrorMessage).filter(Boolean).join('; ');
            return joined || fallback;
        }
        return parsed.message || parsed.title || text;
    } catch {
        return fallback;
    }
}

function stepProductQty(productId, delta) {
    const input = document.getElementById(`qty-${productId}`);
    if (!input) return;
    const current = Number(input.value || 1);
    const next = Math.max(1, current + delta);
    input.value = next;
}

async function loadProducts() {
    const grid = document.getElementById('productsGrid');
    try {
        const res = await fetch(API.products);
        if (!res.ok) throw new Error('Не вдалося завантажити товари');
        const products = await res.json();

        if (!products.length) {
            grid.innerHTML = '<div class="empty">Доступних товарів поки немає.</div>';
            return;
        }

        grid.innerHTML = products.map(p => `
          <div class="product-card">
            <div>
              <div class="product-meta">#${p.id}</div>
              <div class="product-name">${escapeHtml(p.name)}</div>
              <div class="product-price">${formatMoney(p.price)}</div>
            </div>
            <div class="product-actions">
              <button class="step-btn" type="button" onclick="stepProductQty(${p.id}, -1)">-</button>
              <input id="qty-${p.id}" type="number" min="1" value="1" />
              <button class="step-btn" type="button" onclick="stepProductQty(${p.id}, 1)">+</button>
              <button class="primary" type="button" onclick="addItem(${p.id})">У кошик</button>
            </div>
          </div>
        `).join('');
    } catch (err) {
        grid.innerHTML = `<div class="empty">${escapeHtml(err.message)}</div>`;
        showToast(err.message, 'error');
    }
}

async function createOrder() {
    try {
        const res = await fetch(API.orders, { method: 'POST' });
        if (!res.ok) throw new Error('Не вдалося створити кошик');
        const id = await res.json();
        setOrderId(id);
        await loadCart();
        showToast(`Створено кошик #${id}`);
    } catch (err) {
        showToast(err.message, 'error');
    }
}

async function loadCart() {
    const container = document.getElementById('cartItems');
    const totalEl = document.getElementById('cartTotal');
    const statusBadge = document.getElementById('orderStatusBadge');
    const placedAtInfo = document.getElementById('placedAtInfo');
    const checkoutBtn = document.getElementById('checkoutBtn');

    if (!currentOrderId) {
        currentOrderStatus = null;
        statusBadge.textContent = '—';
        statusBadge.className = 'status-pill';
        placedAtInfo.style.display = 'none';
        checkoutBtn.disabled = true;
        container.innerHTML = '<div class="empty">Створи або відкрий кошик, щоб додати товари.</div>';
        totalEl.textContent = formatMoney(0);
        return;
    }

    try {
        const res = await fetch(`${API.orders}/${currentOrderId}`);
        if (res.status === 404) {
            currentOrderStatus = null;
            statusBadge.textContent = 'Not Found';
            statusBadge.className = 'status-pill';
            placedAtInfo.style.display = 'none';
            checkoutBtn.disabled = true;
            container.innerHTML = `<div class="empty">Кошик #${currentOrderId} не знайдено.</div>`;
            totalEl.textContent = formatMoney(0);
            return;
        }
        if (!res.ok) throw new Error('Помилка завантаження кошика');

        const order = await res.json();
        const items = order.items ?? [];
        currentOrderStatus = order.status ?? 'Cart';

        statusBadge.textContent = currentOrderStatus;
        statusBadge.className = currentOrderStatus === 'Placed' ? 'status-pill placed' : 'status-pill';

        if (order.placedAt) {
            const dt = new Date(order.placedAt);
            placedAtInfo.textContent = `Оформлено: ${dt.toLocaleString('uk-UA')}`;
            placedAtInfo.style.display = 'block';
        } else {
            placedAtInfo.style.display = 'none';
        }

        const isPlaced = currentOrderStatus === 'Placed';
        checkoutBtn.disabled = isPlaced || items.length === 0;

        if (!items.length) {
            container.innerHTML = '<div class="empty">Кошик порожній. Додай щось з каталогу!</div>';
        } else {
            container.innerHTML = items.map(item => `
            <div class="cart-item">
              <div>
                <div class="cart-item-title">${escapeHtml(item.productName)}</div>
                <div class="cart-item-sub">Ціна: ${formatMoney(item.price)}</div>
                <div class="qty-controls">
                  <button class="step-btn" type="button" ${isPlaced ? 'disabled' : ''} onclick="changeQuantity(${item.productId}, -1)">-</button>
                  <span class="qty-val">${item.quantity}</span>
                  <button class="step-btn" type="button" ${isPlaced ? 'disabled' : ''} onclick="changeQuantity(${item.productId}, 1)">+</button>
                </div>
              </div>
              <div class="cart-item-right">
                <span>${formatMoney(item.totalPrice)}</span>
                <button class="danger" type="button" ${isPlaced ? 'disabled' : ''} onclick="removeItem(${item.productId})">✕</button>
              </div>
            </div>
          `).join('');
        }

        totalEl.textContent = formatMoney(order.totalAmount);
    } catch (err) {
        showToast(err.message, 'error');
    }
}

async function addItem(productId) {
    if (!currentOrderId) {
        await createOrder();
        if (!currentOrderId) return;
    }

    const qtyInput = document.getElementById(`qty-${productId}`);
    const quantity = Number(qtyInput ? qtyInput.value : 1);

    try {
        const res = await fetch(`${API.orders}/${currentOrderId}/items`, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({ productId, quantity })
        });

        if (res.status === 204) {
            await loadCart();
            showToast('Товар додано в кошик');
            return;
        }

        const msg = await extractErrorMessage(res, 'Не вдалося додати товар');
        showToast(msg, 'error');
    } catch (err) {
        showToast(err.message, 'error');
    }
}

async function changeQuantity(productId, delta) {
    if (!currentOrderId) return;

    try {
        const url = delta < 0
            ? `${API.orders}/${currentOrderId}/items/${productId}/subtract`
            : `${API.orders}/${currentOrderId}/items`;

        const payload = { productId, quantity: delta };

        const res = await fetch(url, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(payload)
        });

        if (res.status === 204) {
            await loadCart();
            showToast(delta < 0 ? 'Кількість зменшено' : 'Кількість збільшено');
            return;
        }

        const msg = await extractErrorMessage(res, 'Не вдалося змінити кількість');
        showToast(msg, 'error');
    } catch (err) {
        showToast(err.message, 'error');
    }
}

async function removeItem(productId) {
    if (!currentOrderId) return;

    try {
        const res = await fetch(`${API.orders}/${currentOrderId}/items/${productId}`, {
            method: 'DELETE'
        });

        if (res.status === 204) {
            await loadCart();
            showToast('Позицію видалено з кошика');
            return;
        }

        const msg = await extractErrorMessage(res, 'Не вдалося видалити позицію');
        showToast(msg, 'error');
    } catch (err) {
        showToast(err.message, 'error');
    }
}

async function checkoutOrder() {
    if (!currentOrderId) {
        showToast('Спочатку створи або відкрий кошик', 'error');
        return;
    }

    try {
        const res = await fetch(`${API.orders}/${currentOrderId}/checkout`, {
            method: 'POST'
        });

        if (res.status === 204) {
            await loadCart();
            showToast(`Замовлення #${currentOrderId} оформлено (Placed)`);
            return;
        }

        const msg = await extractErrorMessage(res, 'Не вдалося оформити замовлення');
        showToast(msg, 'error');
    } catch (err) {
        showToast(err.message, 'error');
    }
}

function escapeHtml(str) {
    return String(str ?? '')
        .replaceAll('&', '&amp;')
        .replaceAll('<', '&lt;')
        .replaceAll('>', '&gt;')
        .replaceAll('"', '&quot;');
}

document.getElementById('newOrderBtn').addEventListener('click', createOrder);
document.getElementById('loadOrderBtn').addEventListener('click', async () => {
    const val = Number(document.getElementById('orderIdInput').value);
    if (!val || val < 1) {
        showToast('Введи коректний ID кошика', 'error');
        return;
    }
    setOrderId(val);
    await loadCart();
});
document.getElementById('checkoutBtn').addEventListener('click', checkoutOrder);

window.addEventListener('DOMContentLoaded', async () => {
    const savedId = Number(localStorage.getItem('merchshop_order_id'));
    if (savedId && savedId > 0) {
        setOrderId(savedId);
    }
    await loadProducts();
    await loadCart();
});