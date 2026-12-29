// A teremfoglaló API címe. Ha az oldal az API wwwroot mappájából jön,
// legyen üres szöveg: "".
const API_BASE = "";

const dateInput = document.getElementById("date");
const tableBody = document.getElementById("bookings");
const emptyText = document.getElementById("empty");
const form = document.getElementById("booking-form");
const message = document.getElementById("message");

async function loadRooms() {
  const response = await fetch(`${API_BASE}/api/rooms`);
  const rooms = await response.json();
  const select = document.getElementById("roomId");
  for (const room of rooms) {
    select.add(new Option(`${room.name} (${room.capacity} fő)`, room.id));
  }
}

async function loadBookings() {
  // 8.1: a dátummező értéke eleve éééé-hh-nn alakú, ezt várja az API.
  const url = `${API_BASE}/api/bookings?date=${dateInput.value}`;
  const response = await fetch(url);
  const bookings = await response.json();
  tableBody.replaceChildren();
  for (const booking of bookings) {
    const row = tableBody.insertRow();
    const timeCell = row.insertCell();
    timeCell.className = "text-nowrap";
    timeCell.textContent =
      `${booking.startTime.slice(0, 5)}–${booking.endTime.slice(0, 5)}`;
    // A textContent nem értelmez HTML-t, ezért a foglalás címe nem tud kódot bevinni.
    row.insertCell().textContent = booking.roomName;
    row.insertCell().textContent = booking.title;
    row.insertCell().textContent = booking.bookedBy;
    const button = document.createElement("button");
    button.className = "btn btn-sm btn-outline-danger";
    button.textContent = "Törlés";
    button.addEventListener("click", () => deleteBooking(booking.id));
    row.insertCell().append(button);
  }
  emptyText.classList.toggle("d-none", bookings.length > 0);
}

async function createBooking(event) {
  event.preventDefault();
  clearErrors();
  const data = new FormData(form);
  // Az üres mezőből null lesz, így az API a „kötelező” üzenetet adja, nem formátumhibát.
  const booking = {
    roomId: data.get("roomId") ? Number(data.get("roomId")) : null,
    date: dateInput.value || null,
    startTime: data.get("startTime") || null,
    endTime: data.get("endTime") || null,
    title: data.get("title"),
    bookedBy: data.get("bookedBy")
  };
  const response = await fetch(`${API_BASE}/api/bookings`, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify(booking)
  });
  if (response.ok) {
    form.reset();
    showMessage("A foglalás elkészült.", "success");
    await loadBookings();
    return;
  }
  const problem = await response.json();
  // 400-nál mezőnként jön a hiba, 409-nél csak egy mondat a detail mezőben.
  if (problem.errors) {
    showErrors(problem.errors);
  } else {
    showMessage(problem.detail ?? problem.title, "danger");
  }
}

async function deleteBooking(id) {
  const response = await fetch(`${API_BASE}/api/bookings/${id}`, {
    method: "DELETE"
  });
  if (response.ok) {
    showMessage("A foglalás törölve.", "success");
  } else {
    const problem = await response.json();
    showMessage(problem.detail ?? problem.title, "danger");
  }
  await loadBookings();
}

// Az API a hibás mezőket PascalCase kulccsal adja (EndTime),
// az űrlapmezők neve camelCase (endTime).
function showErrors(errors) {
  for (const [key, texts] of Object.entries(errors)) {
    const name = key.charAt(0).toLowerCase() + key.slice(1);
    const input = form.elements[name];
    if (input) {
      input.classList.add("is-invalid");
      input.nextElementSibling.textContent = texts.join(" ");
    } else {
      showMessage(texts.join(" "), "danger");
    }
  }
}

function clearErrors() {
  message.classList.add("d-none");
  for (const input of form.querySelectorAll(".is-invalid")) {
    input.classList.remove("is-invalid");
  }
}

function showMessage(text, type) {
  message.className = `alert alert-${type}`;
  message.textContent = text;
}

dateInput.addEventListener("change", loadBookings);
form.addEventListener("submit", createBooking);
loadRooms();
loadBookings();
