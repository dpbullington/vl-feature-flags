<template>
  <v-dialog v-model="dialog" max-width="560" persistent>
    <v-card>
      <v-card-title class="text-h6 pa-4">Add Targeting Rule</v-card-title>
      <v-divider />
      <v-card-text class="pa-4">
        <v-form ref="formRef" @submit.prevent="submit">

          <!-- Priority + Return value -->
          <v-row dense>
            <v-col cols="6">
              <v-text-field
                v-model.number="form.priority"
                label="Priority"
                type="number"
                :rules="[v => v >= 0 || 'Must be ≥ 0']"
                variant="outlined"
                density="compact"
                hint="Lower number = higher priority"
                persistent-hint
                data-testid="input-rule-priority"
              />
            </v-col>
            <v-col cols="6">
              <v-select
                v-model="form.returnValue"
                label="Returns"
                :items="[{ title: 'true', value: true }, { title: 'false', value: false }]"
                item-title="title"
                item-value="value"
                variant="outlined"
                density="compact"
                data-testid="select-rule-return-value"
              />
            </v-col>
          </v-row>

          <!-- Optional description -->
          <v-text-field
            v-model="form.description"
            label="Note (optional)"
            variant="outlined"
            density="compact"
            class="mt-2"
            placeholder="e.g. Beta users in US"
            data-testid="input-rule-description"
          />

          <!-- Condition type selector -->
          <v-select
            v-model="form.conditionType"
            label="Condition Type"
            :items="conditionTypes"
            item-title="label"
            item-value="value"
            variant="outlined"
            density="compact"
            class="mt-2"
            data-testid="select-condition-type"
          />

          <!-- Attribute condition fields -->
          <template v-if="form.conditionType === 'attribute'">
            <v-row dense class="mt-1">
              <v-col cols="5">
                <v-text-field
                  v-model="form.attributeName"
                  label="Attribute"
                  :rules="[v => !!v || 'Required']"
                  variant="outlined"
                  density="compact"
                  placeholder="country"
                  data-testid="input-attribute-name"
                />
              </v-col>
              <v-col cols="3">
                <v-select
                  v-model="form.operator"
                  label="Operator"
                  :items="operators"
                  item-title="label"
                  item-value="value"
                  variant="outlined"
                  density="compact"
                  data-testid="select-operator"
                />
              </v-col>
              <v-col cols="4">
                <v-text-field
                  v-model="form.attributeValue"
                  label="Value"
                  :rules="[v => !!v || 'Required']"
                  variant="outlined"
                  density="compact"
                  placeholder="US"
                  data-testid="input-attribute-value"
                />
              </v-col>
            </v-row>
          </template>

          <!-- Percentage rollout fields -->
          <template v-if="form.conditionType === 'percentage'">
            <v-slider
              v-model="form.percentage"
              :min="1"
              :max="100"
              :step="1"
              label="Rollout %"
              thumb-label="always"
              color="secondary"
              class="mt-4"
              data-testid="slider-percentage"
            />
            <div class="text-caption text-medium-emphasis mt-n2">
              Deterministic per-user bucket based on userId + flagKey.
              Anonymous users always receive <em>false</em>.
            </div>
          </template>

        </v-form>
      </v-card-text>
      <v-divider />
      <v-card-actions class="pa-4">
        <v-spacer />
        <v-btn variant="text" @click="cancel" data-testid="btn-cancel-rule">Cancel</v-btn>
        <v-btn
          color="primary"
          variant="flat"
          :loading="store.loading"
          data-testid="btn-submit-rule"
          @click="submit"
        >
          Add Rule
        </v-btn>
      </v-card-actions>
    </v-card>
  </v-dialog>
</template>

<script setup>
import { ref, watch, computed } from 'vue'
import { useFlagsStore } from '../stores/flagsStore.js'

const props = defineProps({
  modelValue: { type: Boolean, default: false },
  flagKey:    { type: String, required: true },
})

const emit = defineEmits(['update:modelValue', 'added'])

const store   = useFlagsStore()
const dialog  = ref(props.modelValue)
const formRef = ref(null)

watch(() => props.modelValue, v => { dialog.value = v })
watch(dialog, v => emit('update:modelValue', v))

// API accepts lowercase condition types: 'attribute' | 'percentage'
const conditionTypes = [
  { label: 'Attribute match',    value: 'attribute'  },
  { label: 'Percentage rollout', value: 'percentage' },
]

const operators = [
  { label: '=',          value: 'Equals'     },
  { label: '≠',          value: 'NotEquals'  },
  { label: 'Contains',   value: 'Contains'   },
  { label: 'StartsWith', value: 'StartsWith' },
]

const defaultForm = () => ({
  priority:       0,
  description:    '',
  conditionType:  'attribute',
  returnValue:    true,
  // Attribute fields
  attributeName:  '',
  operator:       'Equals',
  attributeValue: '',
  // Percentage fields
  percentage:     25,
})

const form = ref(defaultForm())

/** Builds the rule payload expected by the API. */
const rulePayload = computed(() => {
  const base = {
    priority:      form.value.priority,
    description:   form.value.description,
    conditionType: form.value.conditionType,
    returnValue:   form.value.returnValue,
  }

  if (form.value.conditionType === 'attribute') {
    return {
      ...base,
      attributeName:  form.value.attributeName,
      operator:       form.value.operator,
      attributeValue: form.value.attributeValue,
      percentage:     0,
    }
  }

  return {
    ...base,
    attributeName:  '',
    operator:       'Equals',
    attributeValue: '',
    percentage:     form.value.percentage,
  }
})

async function submit() {
  const { valid } = await formRef.value.validate()
  if (!valid) return

  const updated = await store.addRule(props.flagKey, rulePayload.value)
  if (updated) {
    emit('added', updated)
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
