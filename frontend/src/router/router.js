import { createRouter, createWebHistory } from 'vue-router'
import LoginPage from '@/components/pages/LoginPage.vue'
import HomePage from '@/components/pages/HomePage.vue'
import SignupPage from '@/components/pages/SignupPage.vue'
import Layout from '@/components/layout/Layout.vue'
import OrderSummary from '@/components/pages/OrderSummary.vue'
import CartPage from '@/components/pages/CartPage.vue'
import PaymentPage from '@/components/pages/PaymentPage.vue'

const routes = [
  { path: '/login', name: 'Login', component: LoginPage },
   { path: '/signup', name: 'SignUp', component: SignupPage },
  { 
    path: '/',
    component: Layout,
    meta: { requiresAuth: true },
    children: [
      {
        path: '',
        name: 'HomePage',
        component: HomePage
      },
      {
        path: "/order-summary",          // for cart checkout
        name: "CartOrderSummary",
        component: OrderSummary,
      },
      {
        path: 'orderSummary/:id',
        name: 'OrderSummary',
        component: OrderSummary,
        
      },
      {
        path: 'cart',
        name:'CartPage',
        component: CartPage,
      },
      {
        path:'payment',
        name:'PaymentPage',
        component: PaymentPage
      }
    ]
  }
]

const router = createRouter({
  history: createWebHistory(),
  routes,
})

router.beforeEach((to, from, next) => {
  const token = localStorage.getItem('token');
  if (to.meta.requiresAuth && !token) {
    // If route needs auth and user is not logged in → redirect to login
    next({ name: 'Login' });
  } else {
    next();
  }
});

export default router
