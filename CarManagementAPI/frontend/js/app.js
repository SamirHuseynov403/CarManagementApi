// ==== Adjust this to match your backend port ====
const API_URL = "https://localhost:7029"; // Kestrel HTTPS default in dev, change to your port

// Tabs
const tabBrands = document.getElementById("tab-brands");
const tabCars = document.getElementById("tab-cars");
const panelBrands = document.getElementById("panel-brands");
const panelCars = document.getElementById("panel-cars");
function switchTab(tab) {
    if (tab === "brands") {
        tabBrands.classList.add("active");
        tabCars.classList.remove("active");
        panelBrands.classList.add("active");
        panelCars.classList.remove("active");
    } else {
        tabCars.classList.add("active");
        tabBrands.classList.remove("active");
        panelCars.classList.add("active");
        panelBrands.classList.remove("active");
    }
}

tabBrands.onclick = () => switchTab("brands");
tabCars.onclick = () => switchTab("cars");

// Toast
const toast = document.getElementById("toast");
function showToast(msg, ok = true) {
    toast.textContent = msg;
    toast.className = `toast ${ok ? "ok" : "err"}`;
    toast.classList.remove("hidden");
    setTimeout(() => toast.classList.add("hidden"), 2200);
}
// ===== Brands =====
const brandsTBody = document.querySelector('#brands-table tbody');
const brandForm = document.getElementById('brand-form');
const brandName = document.getElementById('brand-name');
const brandCountry = document.getElementById('brand-country');
const carBrandSelect = document.getElementById('car-brand');
async function loadBrands() {
    brandsTBody.innerHTML = '<tr><td colspan="5">Loading...</td></tr>';
    try {
        const res = await fetch(`${API_URL}/api/brands`);
        const data = await res.json();

        // --- Brands cədvəlini doldurur ---
        brandsTBody.innerHTML = data.map(b => `
<tr>
    <td>${b.id}</td>
    <td>${b.name}</td>
    <td>${b.country ?? ''}</td>
    <td>${b.createDate ? new Date(b.createDate).toLocaleString('az-AZ') : '-'}</td>
    <td>
        <button class="action" onclick="editBrand(${b.id}, '${encodeURIComponent(b.name)}', '${encodeURIComponent(b.country ?? "")}')">Edit</button>
        <button class="action" onclick="deleteBrand(${b.id})">Delete</button>
    </td>
</tr>`).join('');

        // --- Car form üçün brand select ---
        carBrandSelect.innerHTML =
            '<option value="" disabled selected>Select brand</option>' +
            data.map(b => `<option value="${b.id}">${b.name}</option>`).join('');

        // --- Filter üçün brand select ---
        const filterBrandSelect = document.getElementById("filter-brand");
        if (filterBrandSelect) {
            filterBrandSelect.innerHTML =
                '<option value="">Bütün markalar</option>' +
                data.map(b => `<option value="${b.id}">${b.name}</option>`).join('');
        }

    } catch (err) {
        showToast('Failed to load brands', false);
        brandsTBody.innerHTML = '';
    }
}

let isEditingBrand = false;
let currentBrandId = null;
const addBrandButton = document.querySelector('#brand-form button[type="submit"]');
window.editBrand = function (id, encName, encCountry) {
    const name = decodeURIComponent(encName);
    const country = decodeURIComponent(encCountry);

    // Məlumatları inputlara yaz
    brandName.value = name;
    brandCountry.value = country;

    // Redaktə rejiminə keç
    isEditingBrand = true;
    currentBrandId = id;
    addBrandButton.textContent = "Update Brand";
};
window.deleteBrand = async function (id) {
    if (!confirm('Delete this brand (and its cars)?')) return;
    try {
        const res = await fetch(`${API_URL}/api/brands/Delete/${id}`, { method: 'DELETE' });
        if (res.ok) {
            showToast('Brand deleted');
            loadBrands();
            loadCars();
        } else {
            showToast('Delete failed', false);
        }
    } catch {
        showToast('Delete failed', false);
    }
}

brandForm.onsubmit = async (e) => {
    e.preventDefault();
    const name = brandName.value.trim();
    if (!name) return;
    const payload = { name, country: brandCountry.value.trim() || null };

    try {
        let res;
        if (isEditingBrand) {
            // 🔹 Update
            res = await fetch(`${API_URL}/api/brands/Update/${currentBrandId}`, {
                method: 'PUT',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify(payload)
            });
        } else {
            // 🔹 Add new
            res = await fetch(`${API_URL}/api/brands/Create`, {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify(payload)
            });
        }

        if (res.ok) {
            showToast(isEditingBrand ? 'Brand updated ✅' : 'Brand added ✅');
            brandForm.reset();
            loadBrands();
            isEditingBrand = false;
            currentBrandId = null;
            addBrandButton.textContent = "Add Brand";
        } else {
            showToast('❌ Operation failed', false);
        }
    } catch {
        showToast('❌ Operation failed', false);
    }
};

// ===== Cars =====
const carForm = document.getElementById('car-form');
const carModel = document.getElementById('car-model');
const carYear = document.getElementById('car-year');
const carColor = document.getElementById('car-color');
const carPrice = document.getElementById('car-price');
const carImage = document.getElementById('car-image');
const preview = document.getElementById('image-preview');
const carsGrid = document.getElementById('cars-grid');

let isEditing = false;
let currentCarId = null;
const addButton = carForm.querySelector('button[type="submit"]');

carImage.addEventListener('change', () => {
    const file = carImage.files?.[0];
    if (!file) {
        preview.classList.add('hidden');
        return;
    }
    const reader = new FileReader();
    reader.onload = () => {
        preview.src = reader.result;
        preview.classList.remove('hidden');
    };
    reader.readAsDataURL(file);
});

let currentPage = 1;
const pageSize = 4; 
async function filterCars(page = 1) {
    if (typeof page !== "number") page = 1;
    currentPage = page;

    const searchValue = document.getElementById("search-model").value.trim();
    const brandId = document.getElementById("filter-brand").value;
    const sort = document.getElementById("sort-price").value;

    const params = new URLSearchParams();
    if (searchValue) params.append("model", searchValue);
    if (brandId) params.append("brandId", brandId);
    if (sort) params.append("sort", sort);
    params.append("page", currentPage);
    params.append("pageSize", pageSize);

    const res = await fetch(`${API_URL}/api/cars/filter?${params.toString()}`);
    if (!res.ok) {
        console.error("Failed to fetch cars:", res.statusText);
        return;
    }

    const data = await res.json();
    renderCars(data.items || []);
    renderPagination(data.totalPages || 1);
}
async function loadCars() {
    carsGrid.innerHTML = '<div class="card card-body">Loading...</div>';
    try {
        const res = await fetch(`${API_URL}/api/cars`);
        const data = await res.json();
        renderCars(data);
    } catch {
        showToast('Failed to load cars', false);
        carsGrid.innerHTML = '';
    }

    const searchInput = document.getElementById("search-model");
    const filterBrand = document.getElementById("filter-brand");
    const clearFilterBtn = document.getElementById("clear-filter");

    searchInput.addEventListener("input", () => filterCars(1));
    filterBrand.addEventListener("change", () => filterCars(1));
    document.getElementById("sort-price").addEventListener("change", () => filterCars(1));
    clearFilterBtn.addEventListener("click", () => {
        searchInput.value = "";
        filterBrand.value = "";
        filterCars(1);
    });
}
function renderCars(cars) {
    const grid = document.getElementById("cars-grid");
    grid.innerHTML = cars.map(c => `
    <div class="card-car">
        <img src="${API_URL}/Cars/${c.imagePath}" alt="car" onerror="this.src='';"/>
        <div class="card-body">
            <strong> Model: ${c.model} Brand: ${c.brandName}</strong>
            <span> Year: ${c.year} Color: ${c.color ?? ''}</span>
            <span> Price: ${c.price}</span>
            <div class="card-body">
                <button class="action" onclick="editCar(${c.id})">Edit</button>
                <button class="action" onclick="deleteCar(${c.id})">Delete</button>
            </div>
        </div>
    </div>`).join('');
}
function renderPagination(totalPages) {
    const el = document.getElementById("pagination");
    if (!el) return;
    if (!totalPages || totalPages <= 1) {
        el.innerHTML = "";
        return;
    }
    let html = "";
    const btn = (p, label = p) =>
        `<button class="page-btn ${p === currentPage ? "active" : ""}" data-p="${p}">${label}</button>`;
    for (let p = 1; p <= totalPages; p++) html += btn(p);
    el.innerHTML = html;
    el.onclick = (e) => {
        const b = e.target.closest(".page-btn");
        if (!b) return;
        const p = Number(b.dataset.p);
        if (!Number.isFinite(p) || p === currentPage) return;
        filterCars(p);
        window.scrollTo({ top: 0, behavior: "smooth" });
    };
}
carForm.onsubmit = async (e) => {
    e.preventDefault();

    const fd = new FormData();
    fd.append("Model", carModel.value.trim());
    fd.append("Year", carYear.value);
    fd.append("Color", carColor.value.trim());
    fd.append("Price", carPrice.value);
    fd.append("BrandId", carBrandSelect.value);
    if (carImage.files[0]) fd.append("ImagePath", carImage.files[0]);

    try {
        let res;
        if (isEditing) {
            res = await fetch(`${API_URL}/api/cars/Update/${currentCarId}`, {
                method: "PUT",
                body: fd
            });
            addButton.textContent = "Add Car";
        } else {
            res = await fetch(`${API_URL}/api/cars/Create`, {
                method: "POST",
                body: fd
            });
        }

        if (res.ok) {
            showToast(isEditing ? "Car updated ✅" : "Car added ✅");
            carForm.reset();
            preview.classList.add("hidden");
            addButton.textContent = "Add Car";
            isEditing = false;
            currentCarId = null;
            loadCars();
        } else {
            const errorText = await res.text();
            console.error(errorText);
            showToast(`❌ ${errorText || "Failed"}`, false);
        }
    } catch (err) {
        console.error(err);
        showToast("Error occurred ❌", false);
    }
};

loadBrands();
filterCars(1);
