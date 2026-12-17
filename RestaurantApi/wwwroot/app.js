// Referenzen auf die HTML-Elemente aus index.html
const grid = document.getElementById("menu-grid");
const cartList = document.getElementById("cart-list");
const cartTotal = document.getElementById("cart-total");
const orderBtn = document.getElementById("order-btn");
const statusEl = document.getElementById("status");

// Zustand im Browser: geladene Menü-Artikel und Warenkorb (menuItemId -> Menge)
let menuItems = [];
const cart = new Map();

// Formatiert Dezimalzahlen als deutschen Euro-Betrag (z. B. 9.5 -> "9,50 €")
const formatPrice = (value) => `${value.toFixed(2).replace(".", ",")} €`;

// 1. Lädt die Speisekarte vom Backend (GET /menu) und begrenzt auf maximal 9 Artikel
async function loadMenu() {
  const res = await fetch("/menu");
  if (!res.ok) {
    statusEl.textContent = "Menü konnte nicht geladen werden.";
    return;
  }
  menuItems = (await res.json()).slice(0, 9);
  renderMenu();
}

// 2. Zeichnet alle Menü-Artikel als Karten ins 3-Spalten-Grid
function renderMenu() {
  grid.innerHTML = "";
  for (const item of menuItems) {
    const qty = cart.get(item.id) || 0;
    const card = document.createElement("article");
    card.className = "card";

    // Artikel-Infos (Name, Kategorie, Beschreibung)
    const info = document.createElement("div");
    const title = document.createElement("h3");
    title.textContent = item.name;
    const cat = document.createElement("p");
    cat.className = "meta";
    cat.textContent = item.category;
    const desc = document.createElement("p");
    desc.textContent = item.description || "";
    info.append(title, cat, desc);

    // Preis aus der Datenbank und Mengen-Buttons (- / Menge / +)
    const footer = document.createElement("div");
    const price = document.createElement("strong");
    price.textContent = formatPrice(item.price);

    const controls = document.createElement("div");
    controls.className = "controls";
    const minus = document.createElement("button");
    minus.type = "button";
    minus.textContent = "-";
    minus.disabled = qty === 0;
    minus.onclick = () => updateCart(item.id, qty - 1);

    const count = document.createElement("span");
    count.textContent = String(qty);

    const plus = document.createElement("button");
    plus.type = "button";
    plus.textContent = "+";
    plus.onclick = () => updateCart(item.id, qty + 1);

    controls.append(minus, count, plus);
    footer.append(price, controls);
    card.append(info, footer);
    grid.append(card);
  }
}

// 3. Aktualisiert die Menge eines Artikels im Warenkorb und rendert Grid + Summe neu
function updateCart(id, qty) {
  if (qty <= 0) cart.delete(id);
  else cart.set(id, qty);
  statusEl.textContent = "";
  renderMenu();
  renderCart();
}

// 4. Zeigt die gewählten Artikel und die clientseitige Vorschau-Gesamtsumme an
function renderCart() {
  cartList.innerHTML = "";
  let total = 0;

  for (const [id, qty] of cart.entries()) {
    const item = menuItems.find((m) => m.id === id);
    if (!item) continue;
    const line = item.price * qty;
    total += line;

    const li = document.createElement("li");
    li.textContent = `${qty}x ${item.name} – ${formatPrice(line)}`;
    cartList.append(li);
  }

  cartTotal.textContent = `Summe: ${formatPrice(total)}`;
  orderBtn.disabled = cart.size === 0;
}

// 5. Sendet nur Artikel-IDs und Mengen an POST /orders; Endpreis berechnet der Server
orderBtn.addEventListener("click", async () => {
  const items = Array.from(cart.entries()).map(([menuItemId, quantity]) => ({
    menuItemId,
    quantity
  }));

  orderBtn.disabled = true;
  const res = await fetch("/orders", {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify({ items })
  });

  if (!res.ok) {
    statusEl.textContent = "Bestellung fehlgeschlagen.";
    orderBtn.disabled = cart.size === 0;
    return;
  }

  const order = await res.json();
  cart.clear();
  renderMenu();
  renderCart();
  statusEl.textContent = `Bestellung gespeichert (${order.id.slice(0, 8)}) – Summe: ${formatPrice(order.totalAmount)}`;
});

// Initialer Start beim Laden der Seite
loadMenu();
