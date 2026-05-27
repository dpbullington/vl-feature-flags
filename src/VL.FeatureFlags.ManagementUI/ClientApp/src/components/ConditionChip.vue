<template>
  <span class="d-inline-flex align-center gap-1 flex-wrap">
    <v-chip
      size="x-small"
      :color="chipColor"
      :prepend-icon="chipIcon"
      class="font-weight-medium"
    >
      {{ chipLabel }}
    </v-chip>
    <span v-if="detailText" class="text-caption text-medium-emphasis">{{ detailText }}</span>
  </span>
</template>

<script setup>
import { computed } from 'vue'

/**
 * Renders a condition type badge with a human-readable label and optional detail text.
 * @prop {string} conditionType - 'attribute' | 'percentage'  (API-normalised lowercase)
 * @prop {object} details - conditionDetails dictionary from the API response
 */
const props = defineProps({
  conditionType: { type: String, required: true },
  details:       { type: Object, default: null },
})

const chipColor = computed(() => {
  switch (props.conditionType) {
    case 'attribute':  return 'info'
    case 'percentage': return 'secondary'
    default:           return 'default'
  }
})

const chipIcon = computed(() => {
  switch (props.conditionType) {
    case 'attribute':  return 'mdi-filter'
    case 'percentage': return 'mdi-percent'
    default:           return 'mdi-help-circle'
  }
})

const chipLabel = computed(() => {
  switch (props.conditionType) {
    case 'attribute':  return 'Attribute'
    case 'percentage': return 'Rollout'
    default:           return props.conditionType
  }
})

const detailText = computed(() => {
  if (!props.details) return null
  const d = props.details
  // API serialises attribute details with keys: attributeName, operator, value
  if (props.conditionType === 'attribute') {
    return `${d.attributeName ?? '?'} ${d.operator ?? '='} ${d.value ?? '?'}`
  }
  // API serialises percentage details with key: percentage
  if (props.conditionType === 'percentage') {
    return `${d.percentage ?? '?'}%`
  }
  return null
})
</script>
