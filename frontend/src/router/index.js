import { createRouter, createWebHistory } from 'vue-router'
import Dashboard from '../views/Dashboard.vue'
import KanbanBoard from '../views/KanbanBoard.vue'
import Configuration from '../views/Configuration.vue'
import TeamManagement from '../views/TeamManagement.vue'

const routes = [
  {
    path: '/',
    name: 'Dashboard',
    component: Dashboard
  },
  {
    path: '/kanban',
    name: 'KanbanBoard',
    component: KanbanBoard
  },
  {
    path: '/configuration',
    name: 'Configuration',
    component: Configuration
  },
  {
    path: '/team',
    name: 'TeamManagement',
    component: TeamManagement
  }
]

const router = createRouter({
  history: createWebHistory(),
  routes
})

export default router
