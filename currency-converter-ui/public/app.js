const API_URL = 'https://localhost:7027/api/v1';
let token = localStorage.getItem('token');
let currentPage = 1;
const api = axios.create({ baseURL: API_URL });
api.interceptors.request.use(config => {
    const currentToken = localStorage.getItem('token');
    if (currentToken)
        config.headers.Authorization = `Bearer ${currentToken}`;
    return config;
});

// Login
window.login = async () => {
    const username = document.getElementById('username').value;
    const password = document.getElementById('password').value;
    const errorEl = document.getElementById('loginError');
    try {
        const { data } = await api.post('/Auth/login', { username, password });
        token = data.token;
        localStorage.setItem('token', token);
        document.getElementById('loginScreen').classList.add('hidden');
        document.getElementById('mainApp').classList.remove('hidden');
        window.getLatestRates();
    }
    catch (err) {
        errorEl.textContent = err.response?.data?.message || 'Login failed';
        errorEl.classList.remove('hidden');
    }
};
// Logout
window.logout = () => {
    localStorage.removeItem('token');
    token = null;
    location.reload();
};
// Convert Currency
window.convert = async () => {
    const amount = parseFloat(document.getElementById('amount').value);
    const from = document.getElementById('fromCurrency').value;
    const to = document.getElementById('toCurrency').value;
    const errorEl = document.getElementById('convertError');
    const resultEl = document.getElementById('convertResult');
    errorEl.classList.add('hidden');
    resultEl.classList.add('hidden');
    try {
        const { data } = await api.post('/Currency/convert', { amount, from, to });
        resultEl.innerHTML = `<h3>${data.result.toFixed(2)} ${data.to}</h3><p>${data.amount} ${data.from} × ${data.rate.toFixed(4)}</p>`;
        resultEl.classList.remove('hidden');
    }
    catch (err) {
        errorEl.textContent = err.response?.data?.message || 'Conversion failed';
        errorEl.classList.remove('hidden');
    }
};
// Get Latest Rates
window.getLatestRates = async () => {
    const base = document.getElementById('baseCurrency').value;
    const errorEl = document.getElementById('latestError');
    const ratesEl = document.getElementById('latestRates');
    errorEl.classList.add('hidden');
    try {
        const { data } = await api.get(`/Currency/latest?baseCurrency=${base}`);
        const html = `<div class="rates-grid">${Object.entries(data.rates).slice(0, 12).map(([curr, rate]) => `<div class="rate-item"><strong>${curr}</strong>${rate.toFixed(4)}</div>`).join('')}</div>`;
        ratesEl.innerHTML = html;
    }
    catch (err) {
        errorEl.textContent = err.response?.data?.message || 'Failed to fetch rates';
        errorEl.classList.remove('hidden');
    }
};
// Get Historical Rates
window.getHistoricalRates = async (page = 1) => {
    currentPage = page;
    const base = document.getElementById('histBaseCurrency').value;
    const startDate = document.getElementById('startDate').value;
    const endDate = document.getElementById('endDate').value;
    const errorEl = document.getElementById('histError');
    const ratesEl = document.getElementById('histRates');
    const paginationEl = document.getElementById('pagination');
    errorEl.classList.add('hidden');
    try {
        const { data } = await api.get(`/Currency/historical?baseCurrency=${base}&startDate=${startDate}&endDate=${endDate}&page=${page}&pageSize=10`);
        const html = `<table><thead><tr><th>Date</th>${Object.keys(data.rates[0]?.rates || {}).slice(0, 5).map(c => `<th>${c}</th>`).join('')}</tr></thead><tbody>${data.rates.map((r) => `<tr><td>${new Date(r.date).toLocaleDateString()}</td>${Object.values(r.rates).slice(0, 5).map((v) => `<td>${v.toFixed(4)}</td>`).join('')}</tr>`).join('')}</tbody></table>`;
        ratesEl.innerHTML = html;
        const totalPages = Math.ceil(data.totalCount / data.pageSize);
        paginationEl.innerHTML = `
            <button onclick="getHistoricalRates(${page - 1})" ${page === 1 ? 'disabled' : ''}>Previous</button>
            <span>Page ${page} of ${totalPages}</span>
            <button onclick="getHistoricalRates(${page + 1})" ${page >= totalPages ? 'disabled' : ''}>Next</button>
        `;
        paginationEl.classList.remove('hidden');
    }
    catch (err) {
        errorEl.textContent = err.response?.data?.message || 'Failed to fetch historical rates';
        errorEl.classList.remove('hidden');
    }
};
// Check if already logged in on page load
document.addEventListener('DOMContentLoaded', () => {
    if (token) {
        document.getElementById('loginScreen').classList.add('hidden');
        document.getElementById('mainApp').classList.remove('hidden');
        window.getLatestRates();
    }
});
