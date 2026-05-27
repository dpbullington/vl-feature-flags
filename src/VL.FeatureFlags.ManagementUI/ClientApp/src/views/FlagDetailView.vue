<template>
  <div v-if="flag">
    <!-- Breadcrumb + header -->
    <v-breadcrumbs
      :items="[{ title: 'Feature Flags', to: '/flags' }, { title: flag.key }]"
      class="pa-0 mb-4"
    />

    <div class="d-flex align-center mb-6">
      <div>
        <h1 class="text-h5 font-weight-bold" data-testid="flag-key-heading">{{ flag.key }}</h1>
        <p class="text-medium-emphasis mt-1">{{ flag.description || 'No description' }}</p>
      </div>
      <v-spacer />

      <!-- Enable / Disable toggle -->
      <v-btn
        :color="flag.isEnabled ? 'warning' : 'success'"
        :prepend-icon="flag.isEnabled ? 'mdi-pause-circle' : 'mdi-play-circle'"
        variant="flat"
        class="mr-2"
        :loading="store.loading"
        :data-testid="`btn-toggle-${flag.key}`"
        @click="toggle"
      >
        {{ flag.isEnabled ? 'Disable' : 'Enable' }}
      </v-btn>

      <!-- Delete flag -->
      <v-btn
        color="error"
        variant="outlined"
        prepend-icon="mdi-delete"
        :loading="store.loading"
        data-testid="btn-delete-flag"
        @click="deleteDialog = true"
      >
        Delete Flag
      </v-btn>
    </div>

    <!-- Flag details card -->
    <v-row>
      <v-col cols="12" md="4">
        <v-card elevation="1" class="mb-4">
          <v-card-title class="text-subtitle-1">Details</v-card-title>
          <v-divider />
          <v-list density="compact">
            <v-list-item title="Key"          :subtitle="flag.key" prepend-icon="mdi-key" />
            <v-list-item title="Default Value" prepend-icon="mdi-toggle-switch">
              <template #subtitle>
                <v-chip size="x-small" :color="flag.defaultValue ? 'primary' : 'default'">
                  {{ flag.defaultValue ? 'true' : 'false' }}
                </v-chip>
              </template>
            </v-list-item>
            <v-list-item title="Status" prepend-icon="mdi-information">
              <template #subtitle>
                <v-chip
                  size="x-small"
                  :color="flag.isEnabled ? 'success' : 'default'"
                  :data-testid="`status-badge-${flag.key}`"
                >
                  {{ flag.isEnabled ? 'Enabled' : 'Disabled' }}
                </v-chip>
              </template>
            </v-list-item>
          </v-list>
        </v-card>

        <!-- Evaluate pane -->
        <v-card elevation="1">
          <v-card-title class="text-subtitle-1">Try It</v-card-title>
          <v-divider />
          <v-card-text>
            <v-text-field
              v-model="evalUserId"
              label="User ID"
              density="compact"
              variant="outlined"
              class="mb-2"
              placeholder="user-123"
            />
            <v-btn
              block
              color="secondary"
              variant="flat"
              prepend-icon="mdi-play"
              :loading="store.loading"
              data-testid="btn-evaluate"
              @click="evaluate"
            >
              Evaluate
            </v-btn>
            <v-card v-if="evalResult" class="mt-3 pa-3" color="surface-variant" rounded data-testid="eval-result-card">
              <div class="text-caption mb-1">Result</div>
              <v-chip :color="evalResult.value ? 'success' : 'default'" size="small" class="mr-2">
                {{ evalResult.value ? 'true' : 'false' }}
              </v-chip>
              <v-chip size="small" variant="outlined">{{ evalResult.reason }}</v-chip>
              <div v-if="evalResult.ruleDescription" class="text-caption mt-1">
                Matched: {{ evalResult.ruleDescription }}
              </div>
            </v-card>
          </v-card-text>
        </v-card>
      </v-col>

      <!-- Targeting rules -->
      <v-col cols="12" md="8">
        <v-card elevation="1">
          <v-card-title class="d-flex align-center text-subtitle-1">
            Targeting Rules
            <v-spacer />
            <v-btn
              color="primary"
              variant="text"
              prepend-icon="mdi-plus"
              size="small"
              data-testid="btn-add-rule"
              @click="addRuleDialog = true"
            >
              Add Rule
            </v-btn>
          </v-card-title>
          <v-divider />

          <v-data-table
            :items="flag.rules"
            :headers="ruleHeaders"
            item-value="id"
            no-data-text="No targeting rules — flag returns its default value for every user."
            density="compact"
            data-testid="rules-table"
          >
            <template #item.condition="{ item }">
              <condition-chip :condition-type="item.conditionType" :details="item.conditionDetails" />
            </template>
            <template #item.returnValue="{ item }">
              <v-chip size="x-small" :color="item.returnValue ? 'success' : 'default'">
                {{ item.returnValue ? 'true' : 'false' }}
              </v-chip>
            </template>
            <template #item.actions="{ item }">
              <v-btn
                icon="mdi-delete"
                variant="text"
                size="small"
                color="error"
                :data-testid="`btn-delete-rule-${item.id}`"
                @click="removeRule(item.id)"
              />
            </template>
          </v-data-table>
        </v-card>
      </v-col>
    </v-row>

    <!-- Add rule dialog -->
    <add-rule-dialog
      v-model="addRuleDialog"
      :flag-key="flag.key"
      @added="addRuleDialog = false"
    />

    <!-- Delete flag confirmation -->
    <v-dialog v-model="deleteDialog" max-width="420" persistent>
      <v-card>
        <v-card-title class="text-h6 pa-4">Delete Flag</v-card-title>
        <v-card-text>Delete <strong>{{ flag.key }}</strong>? This cannot be undone.</v-card-text>
        <v-card-actions class="pa-4 pt-0">
          <v-spacer />
          <v-btn variant="text" @click="deleteDialog = false">Cancel</v-btn>
          <v-btn
            color="error"
            variant="flat"
            :loading="store.loading"
            data-testid="btn-confirm-delete-flag"
            @click="executeDelete"
          >
            Delete
          </v-btn>
        </v-card-actions>
      </v-card>
    </v-dialog>
  </div>

  <!-- Loading state -->
  <div v-else-if="store.loading" class="d-flex justify-center mt-10">
    <v-progress-circular indeterminate color="primary" />
  </div>

  <!-- Not found -->
  <div v-else class="text-center mt-10">
    <v-icon icon="mdi-flag-off-outline" size="64" color="medium-emphasis" />
    <p class="text-h6 mt-4">Flag not found</p>
    <v-btn to="/flags" class="mt-4" prepend-icon="mdi-arrow-left">Back to Flags</v-btn>
  </div>
</template>

<script setup>
import { ref, computed, onMounted } from 'vue'
import { useRouter }        from 'vue-router'
import { useFlagsStore }    from '../stores/flagsStore.js'
import AddRuleDialog        from '../components/AddRuleDialog.vue'
import ConditionChip        from '../components/ConditionChip.vue'

// Note: `key` is a Vue 3 reserved special attribute and cannot be a component prop.
// The router maps the `:key` route param to `flagKey` via a props function.
const props = defineProps({ flagKey: { type: String, required: true } })
const store  = useFlagsStore()
const router = useRouter()

const addRuleDialog = ref(false)
const deleteDialog  = ref(false)
const evalUserId    = ref('')
const evalResult    = ref(null)

const flag = computed(() => store.currentFlag)

const ruleHeaders = [
  { title: 'Priority',  key: 'priority',    width: '80px'  },
  { title: 'Condition', key: 'condition',   sortable: false },
  { title: 'Returns',   key: 'returnValue', sortable: false },
  { title: 'Note',      key: 'description', sortable: false },
  { title: '',          key: 'actions',     sortable: false, align: 'end', width: '60px' },
]

onMounted(() => store.fetchFlag(props.flagKey))

async function toggle() {
  await store.toggleEnabled(flag.value.key, flag.value.isEnabled)
}

async function removeRule(ruleId) {
  await store.removeRule(flag.value.key, ruleId)
}

async function executeDelete() {
  await store.deleteFlag(flag.value.key)
  router.push('/flags')
}

async function evaluate() {
  evalResult.value = await store.evaluateFlag(flag.value.key, {
    userId: evalUserId.value || null,
    attributes: {},
  })
}
</script>
