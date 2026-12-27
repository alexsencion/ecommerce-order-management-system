import 'bootstrap/dist/css/bootstrap.min.css';
import { initCustomersPage } from './pages/customers';
import { initProductsPage } from './pages/products';
import { initOrdersPage } from "./pages/orders";
import { initDashboardPage } from './pages/dashboard';

const app = document.getElementById('app')!;

const routes: Record<string, (container: HTMLElement) => void> = {
    dashboard: initDashboardPage,
    customers: initCustomersPage,
    products: initProductsPage,
    orders: initOrdersPage
};

function router(): void {
    const hash = window.location.hash.replace('#', '') || 'dashboard';

    document.querySelectorAll('.nav-item').forEach((el) => {
        el.classList.toggle('active', (el as HTMLElement).dataset.page === hash);
    });

    app.innerHTML = '';
    const init = routes[hash];
    if (init) {
        init(app);
    } else {
        app.innerHTML = '<p class="text-muted mt-4">Page not found.</p>'
    }
}

window.addEventListener('hashchange', router);
router();