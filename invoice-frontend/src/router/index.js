import { createRouter, createWebHistory } from 'vue-router'
import HomeView from '../views/HomeView.vue'
import CustomersView from '../views/CustomersView.vue'
import ProductsView from '../views/ProductsView.vue'
import InvoicesView from '../views/InvoicesView.vue'
import CreateInvoiceView from '../views/CreateInvoiceView.vue'

const router = createRouter({
  history: createWebHistory(),
  routes: [
    { path: '/', component: HomeView },
    { path: '/customers', component: CustomersView },
    { path: '/products', component: ProductsView },
    { path: '/invoices', component: InvoicesView },
    { path: '/invoices/create', component: CreateInvoiceView }
  ]
})

export default router
