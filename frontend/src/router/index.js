import { createRouter, createWebHistory } from 'vue-router'
import axios from 'axios'

const routes = [
  {
    path: '/',
    name: 'home',
    component: () => import('@/views/HomePage.vue')
  },
  {
    path: '/signin',
    name: 'signin',
    component: () => import('@/views/SignIn.vue')
  },
  {
    path: '/signup',
    name: 'signup',
    component: () => import('@/views/SignUp.vue')
  },
  {
    path: '/account',
    name: 'account',
    component: () => import('@/views/Account.vue'),
    meta: { requiresAuth: true }
  },
  {
  path: '/account/manager',
  name: 'managerAccount',
  component: () => import('@/components/ManagerAccount/ManagerAccount.vue'),
  meta: { requiresAuth: true }
},
{
  path: '/account/admin',
  name: 'adminAccount',
  component: () => import('@/components/AdminAccount/AdminAccount.vue'),
  meta: { requiresAuth: true }
}
]

const router = createRouter({
  history: createWebHistory(import.meta.env.BASE_URL),
  routes
})

router.beforeEach(async (to, from, next) => {
  if (to.meta.requiresAuth) {
    try {
      await axios.get('http://localhost:5144/api/auth/check-session', {
        withCredentials: true
      })
      next()
    } catch {
      next('/signin') 
    }
  } else {
    next()
  }
})

export default router
