import { createRouter, createWebHistory } from 'vue-router'
import PersonasListView from '../views/PersonasListView.vue'
import PersonaCreateView from '../views/PersonaCreateView.vue'
import PersonaDetailView from '../views/PersonaDetailView.vue'
import PersonaEditView from '../views/PersonaEditView.vue'

const routes = [
  {
    path: '/',
    redirect: '/personas'
  },
  {
    path: '/personas',
    name: 'personas-list',
    component: PersonasListView
  },
  {
    path: '/personas/nueva',
    name: 'persona-create',
    component: PersonaCreateView
  },
  {
    path: '/personas/:id',
    name: 'persona-detail',
    component: PersonaDetailView,
    props: true
  },
  {
    path: '/personas/:id/editar',
    name: 'persona-edit',
    component: PersonaEditView,
    props: true
  }
]

const router = createRouter({
  history: createWebHistory(),
  routes
})

export default router