import { defineStore } from 'pinia'
import { reactive } from 'vue'

/**
 * Global toast/snackbar store used by any component that needs feedback.
 * App.vue renders the Vuetify v-snackbar driven by this store.
 */
export const useSnackbarStore = defineStore('snackbar', () => {
  const snackbar = reactive({ show: false, text: '', color: 'success', icon: 'mdi-check-circle' })

  function success(text) {
    snackbar.text  = text
    snackbar.color = 'success'
    snackbar.icon  = 'mdi-check-circle'
    snackbar.show  = true
  }

  function error(text) {
    snackbar.text  = text
    snackbar.color = 'error'
    snackbar.icon  = 'mdi-alert-circle'
    snackbar.show  = true
  }

  return { ...snackbar, show: snackbar, success, error }
})
