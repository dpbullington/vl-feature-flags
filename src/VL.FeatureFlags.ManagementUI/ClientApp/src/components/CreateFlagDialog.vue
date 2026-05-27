<template>
  <v-dialog v-model="dialog" max-width="520" persistent>
    <v-card>
      <v-card-title class="text-h6 pa-4">Create Feature Flag</v-card-title>
      <v-divider />
      <v-card-text class="pa-4">
        <v-form ref="formRef" @submit.prevent="submit">
          <v-text-field
            v-model="form.key"
            label="Flag Key"
            :rules="keyRules"
            variant="outlined"
            density="compact"
            class="mb-3"
            placeholder="my-feature-flag"
            hint="Lowercase letters, numbers, and hyphens only."
            persistent-hint
            data-testid="input-flag-key"
          />
          <v-text-field
            v-model="form.description"
            label="Description"
            variant="outlined"
            density="compact"
            class="mb-3"
            placeholder="Optional description"
            data-testid="input-flag-description"
          />
          <div class="d-flex gap-4">
            <v-checkbox
              v-model="form.defaultValue"
              label="Default value: true"
              density="compact"
              hide-details
              data-testid="checkbox-default-value"
            />
            <v-checkbox
              v-model="form.isEnabled"
              label="Enable immediately"
              density="compact"
              hide-details
              data-testid="checkbox-is-enabled"
            />
          </div>
        </v-form>
      </v-card-text>
      <v-divider />
      <v-card-actions class="pa-4">
        <v-spacer />
        <v-btn variant="text" @click="cancel" data-testid="btn-cancel-create">Cancel</v-btn>
        <v-btn
          color="primary"
          variant="flat"
          :loading="store.loading"
          data-testid="btn-submit-create"
          @click="submit"
        >
          Create
        </v-btn>
      </v-card-actions>
    </v-card>
  </v-dialog>
</template>

<script setup>
import { ref, watch } from 'vue'
import { useFlagsStore } from '../stores/flagsStore.js'

const props = defineProps({
  modelValue: { type: Boolean, default: false },
})

const emit = defineEmits(['update:modelValue', 'created'])

const store   = useFlagsStore()
const dialog  = ref(props.modelValue)
const formRef = ref(null)

const defaultForm = () => ({ key: '', description: '', defaultValue: false, isEnabled: true })
const form = ref(defaultForm())

watch(() => props.modelValue, v => { dialog.value = v })
watch(dialog, v => emit('update:modelValue', v))

const keyRules = [
  v => !!v || 'Key is required.',
  v => /^[a-z0-9-]+$/.test(v) || 'Only lowercase letters, numbers, and hyphens.',
  v => v.length >= 2 || 'Must be at least 2 characters.',
]

async function submit() {
  const { valid } = await formRef.value.validate()
  if (!valid) return

  const created = await store.createFlag({ ...form.value })
  if (created) {
    emit('created', created)
    reset()
  }
}

function cancel() {
  dialog.value = false
  reset()
}

function reset() {
  form.value = defaultForm()
  formRef.value?.resetValidation()
}
</script>
