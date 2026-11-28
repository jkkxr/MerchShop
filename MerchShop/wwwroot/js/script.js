const API = {
    products: '/api/product',
    orders: '/api/orders'
};

let currentOrderId = null;
let toastTimer = null;

function showToast(message, type = 'ok') {
    const el = document.getElementById('toast');
    el.textContent = message;
    el.className = `toast show ${type}`;
    clearTimeout(toastTimer);
    toastTimer = setTimeout(() => {
        el.className = 'toast';
    }, 3200);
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
              <input id="qty-${p.id}" type="number" min="1" value="1" />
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

    if (!currentOrderId) {
        container.innerHTML = '<div class="empty">Створи або відкрий кошик, щоб додати товари.</div>';
        totalEl.textContent = formatMoney(0);
        return;
    }

    try {
        const res = await fetch(`${API.orders}/${currentOrderId}`);
        if (res.status === 404) {
            container.innerHTML = `<div class="empty">Кошик #${currentOrderId} не знайдено.</div>`;
            totalEl.textContent = formatMoney(0);
            return;
        }
        if (!res.ok) throw new Error('Помилка завантаження кошика');

        const order = await res.json();
        const items = order.items ?? [];

        if (!items.length) {
            container.innerHTML = '<div class="empty">Кошик порожній. Додай щось з каталогу!</div>';
        } else {
            container.innerHTML = items.map(item => `
            <div class="cart-item">
              <div>
                <div class="cart-item-title">${escapeHtml(item.productName)}</div>
                <div class="cart-item-sub">${item.quantity} × ${formatMoney(item.price)}</div>
              </div>
              <div class="cart-item-right">
                <span>${formatMoney(item.totalPrice)}</span>
                <button class="danger" type="button" onclick="removeItem(${item.productId})">✕</button>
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

        if (res.status === 400) {
            const errors = await res.json();
            const msg = Array.isArray(errors)
                ? errors.map(e => e.errorMessage || e.ErrorMessage).filter(Boolean).join('; ')
                : 'Помилка валідації';
            showToast(msg || 'Некоректні дані', 'error');
            return;
        }

        if (res.status === 404) {
            showToast('Кошик або товар не знайдено', 'error');
            return;
        }

        throw new Error('Не вдалося додати товар');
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

        if (res.status === 404) {
            showToast('Позицію або кошик не знайдено', 'error');
            return;
        }

        throw new Error('Не вдалося видалити позицію');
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

(async function init() {
    await loadProducts();
    const savedId = Number(localStorage.getItem('merchshop_order_id'));
    if (savedId > 0) {
        setOrderId(savedId);
        await loadCart();
    }
})();