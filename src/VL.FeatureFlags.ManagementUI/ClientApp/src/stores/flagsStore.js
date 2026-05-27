import { defineStore } from 'pinia'
import { ref } from 'vue'
import { flagsApi } from '../api/flagsApi.js'
import { useSnackbarStore } from './snackbarStore.js'

/**
 * Central store for feature-flag state.
 * Components call the async actions; the store manages loading / error state.
 */
export const useFlagsStore = defineStore('flags', () => {
  const flags       = ref([])
  const currentFlag = ref(null)
  const loading     = ref(false)
  const snackbar    = useSnackbarStore()

  // ── Helpers ────────────────────────────────────────────────────────────────

  async function withLoading(fn) {
    loading.value = true
    try       { return await fn() }
    catch (e) { snackbar.error(e?.response?.data?.detail ?? e.message ?? 'Unexpected error'); throw e }
    finally   { loading.value = false }
  }

  // ── Actions ────────────────────────────────────────────────────────────────

  async function fetchFlags() {
    return withLoading(async () => {
      flags.value = await flagsApi.getAll()
    })
  }

  async function fetchFlag(key) {
    return withLoading(async () => {
      currentFlag.value = await flagsApi.getByKey(key)
    })
  }

  async function createFlag(data) {
    return withLoading(async () => {
      const created = await flagsApi.create(data)
      flags.value.push(created)
      snackbar.success(`Flag "${created.key}" created.`)
      return created
    })
  }

  async function deleteFlag(key) {
    return withLoading(async () => {
      await flagsApi.delete(key)
      flags.value = flags.value.filter(f => f.key !== key)
      if (currentFlag.value?.key === key) currentFlag.value = null
      snackbar.success(`Flag "${key}" deleted.`)
    })
  }

  async function toggleEnabled(key, currentlyEnabled) {
    return withLoading(async () => {
      if (currentlyEnabled) await flagsApi.disable(key)
      else                  await flagsApi.enable(key)
      // Refresh so UI reflects new state
      if (currentFlag.value?.key === key) await fetchFlag(key)
      await fetchFlags()
      snackbar.success(`Flag "${key}" ${currentlyEnabled ? 'disabled' : 'enabled'}.`)
    })
  }

  async function addRule(key, rule) {
    return withLoading(async () => {
      const updated = await flagsApi.addRule(key, rule)
      currentFlag.value = updated
      snackbar.success('Rule added.')
      return updated
    })
  }

  async function removeRule(key, ruleId) {
    return withLoading(async () => {
      await flagsApi.removeRule(key, ruleId)
      await fetchFlag(key)
      snackbar.success('Rule removed.')
    })
  }

  async function evaluateFlag(key, context) {
    return withLoading(async () => flagsApi.evaluate(key, context))
  }

  return {
    flags, currentFlag, loading,
    fetchFlags, fetchFlag,
    createFlag, deleteFlag, toggleEnabled,
    addRule, removeRule,
    evaluateFlag,
  }
})
