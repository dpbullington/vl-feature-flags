import { createRouter, createWebHistory } from 'vue-router'
import FlagsListView  from '../views/FlagsListView.vue'
import FlagDetailView from '../views/FlagDetailView.vue'

const routes = [
  { path: '/',          redirect: '/flags' },
  { path: '/flags',     name: 'flags-list',   component: FlagsListView  },
  // `key` is a reserved Vue 3 special attribute and cannot be a component prop.
  // Use a props function to re-map the route param to `flagKey`.
  { path: '/flags/:key', name: 'flag-detail', component: FlagDetailView,
    props: route => ({ flagKey: route.params.key }) },
]

export default createRouter({
  history: createWebHistory(),
  routes,
})
