// location-api.js
// Handles fetching data from Vietnam Provinces API (v2) and populating dropdowns.

const API_BASE_URL = 'https://provinces.open-api.vn/api/v2';

/**
 * Initialize location cascading dropdowns.
 * @param {string} provinceSelectId - ID of the Province <select> element.
 * @param {string} wardSelectId - ID of the Ward <select> element.
 * @param {string} provinceHiddenId - ID of the hidden input for Province Name (optional).
 * @param {string} wardHiddenId - ID of the hidden input for Ward Name (optional).
 * @param {string} initialProvince - Initial Province name to select (optional).
 * @param {string} initialWard - Initial Ward name to select (optional).
 */
async function initLocationDropdowns(provinceSelectId, wardSelectId, provinceHiddenId = null, wardHiddenId = null, initialProvince = "", initialWard = "") {
    const provinceSelect = document.getElementById(provinceSelectId);
    const wardSelect = document.getElementById(wardSelectId);
    const provinceHidden = provinceHiddenId ? document.getElementById(provinceHiddenId) : null;
    const wardHidden = wardHiddenId ? document.getElementById(wardHiddenId) : null;

    if (!provinceSelect || !wardSelect) return;

    // Reset Dropdowns
    provinceSelect.innerHTML = '<option value="">-- Chọn Tỉnh / Thành phố --</option>';
    wardSelect.innerHTML = '<option value="">-- Chọn Phường / Xã --</option>';
    wardSelect.disabled = true;

    try {
        // Fetch Provinces
        const response = await fetch(`${API_BASE_URL}/p/`);
        const provinces = await response.json();

        provinces.forEach(p => {
            const option = document.createElement('option');
            option.value = p.code;
            option.textContent = p.name;
            option.dataset.name = p.name;
            provinceSelect.appendChild(option);
        });

        // Pre-select province if provided
        if (initialProvince) {
            const optionToSelect = Array.from(provinceSelect.options).find(opt => opt.text === initialProvince);
            if (optionToSelect) {
                provinceSelect.value = optionToSelect.value;
                await loadWards(provinceSelect.value, wardSelect, wardHidden, initialWard);
                if (provinceHidden) provinceHidden.value = optionToSelect.dataset.name;
            }
        }

        // On Province Change
        provinceSelect.addEventListener('change', async (e) => {
            const selectedOption = e.target.options[e.target.selectedIndex];
            if (provinceHidden && selectedOption) {
                provinceHidden.value = selectedOption.value ? selectedOption.dataset.name : '';
            }
            
            wardSelect.innerHTML = '<option value="">-- Chọn Phường / Xã --</option>';
            if (wardHidden) wardHidden.value = '';
            
            if (e.target.value) {
                await loadWards(e.target.value, wardSelect, wardHidden, "");
            } else {
                wardSelect.disabled = true;
            }
        });

        // On Ward Change
        wardSelect.addEventListener('change', (e) => {
            const selectedOption = e.target.options[e.target.selectedIndex];
            if (wardHidden && selectedOption) {
                wardHidden.value = selectedOption.value ? selectedOption.dataset.name : '';
            }
        });

    } catch (error) {
        console.error('Error fetching provinces:', error);
    }
}

async function loadWards(provinceCode, wardSelect, wardHidden, initialWard) {
    wardSelect.disabled = true;
    wardSelect.innerHTML = '<option value="">Đang tải...</option>';
    
    try {
        const response = await fetch(`${API_BASE_URL}/p/${provinceCode}?depth=2`);
        const data = await response.json();
        
        wardSelect.innerHTML = '<option value="">-- Chọn Phường / Xã --</option>';
        if (data.wards && data.wards.length > 0) {
            data.wards.forEach(w => {
                const option = document.createElement('option');
                option.value = w.code;
                option.textContent = w.name;
                option.dataset.name = w.name;
                wardSelect.appendChild(option);
            });
            wardSelect.disabled = false;

            // Pre-select ward if provided
            if (initialWard) {
                const optionToSelect = Array.from(wardSelect.options).find(opt => opt.text === initialWard);
                if (optionToSelect) {
                    wardSelect.value = optionToSelect.value;
                    if (wardHidden) wardHidden.value = optionToSelect.dataset.name;
                }
            }
        }
    } catch (error) {
        console.error('Error fetching wards:', error);
        wardSelect.innerHTML = '<option value="">Lỗi tải dữ liệu</option>';
    }
}
