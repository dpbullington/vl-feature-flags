<template>
  <div>
    <!-- Page header -->
    <div class="d-flex align-center mb-6">
      <div>
        <h1 class="text-h5 font-weight-bold" data-testid="page-title">Feature Flags</h1>
        <p class="text-medium-emphasis mt-1">Manage flag definitions, targeting rules, and rollout percentages.</p>
      </div>
      <v-spacer />
      <v-btn
        color="primary"
        prepend-icon="mdi-plus"
        @click="createDialog = true"
        data-testid="btn-create-flag"
      >
        Create Flag
      </v-btn>
    </div>

    <!-- Flags table -->
    <v-card elevation="1">
      <v-data-table
        :items="store.flags"
        :headers="headers"
        :loading="store.loading"
        item-value="key"
        hover
        data-testid="flags-table"
        @click:row="(_, { item }) => navigateToFlag(item.key)"
      >
        <!-- Status chip -->
        <template #item.isEnabled="{ item }">
          <v-chip
            :color="item.isEnabled ? 'success' : 'default'"
            :prepend-icon="item.isEnabled ? 'mdi-check-circle' : 'mdi-pause-circle'"
            size="small"
            :data-testid="`status-${item.key}`"
          >
            {{ item.isEnabled ? 'Enabled' : 'Disabled' }}
          </v-chip>
        </template>

        <!-- Default value chip -->
        <template #item.defaultValue="{ item }">
          <v-chip size="small" :color="item.defaultValue ? 'primary' : 'default'">
            {{ item.defaultValue ? 'true' : 'false' }}
          </v-chip>
        </template>

        <!-- Rules count -->
        <template #item.rules="{ item }">
          <v-chip size="small" prepend-icon="mdi-filter-variant">
            {{ item.rules?.length ?? 0 }}
          </v-chip>
        </template>

        <!-- Row actions -->
        <template #item.actions="{ item }">
          <div class="d-flex gap-1" @click.stop>
            <v-btn
              icon="mdi-pencil"
              variant="text"
              size="small"
              title="Edit"
              :to="{ name: 'flag-detail', params: { key: item.key } }"
            />
            <v-btn
              icon="mdi-delete"
              variant="text"
              size="small"
              color="error"
              title="Delete"
              :data-testid="`btn-delete-${item.key}`"
              @click="confirmDelete(item)"
            />
          </div>
        </template>

        <template #no-data>
          <div class="text-center pa-6">
            <v-icon icon="mdi-flag-off-outline" size="48" color="medium-emphasis" />
            <p class="mt-2 text-medium-emphasis">No flags yet. Create your first flag above.</p>
          </div>
        </template>
      </v-data-table>
    </v-card>

    <!-- Create flag dialog -->
    <create-flag-dialog
      v-model="createDialog"
      @created="onFlagCreated"
    />

    <!-- Delete confirmation -->
    <v-dialog v-model="deleteDialog" max-width="420" persistent>
      <v-card>
        <v-card-title class="text-h6 pa-4">Delete Flag</v-card-title>
        <v-card-text>
          Delete <strong>{{ flagToDelete?.key }}</strong>? This cannot be undone.
        </v-card-text>
        <v-card-actions class="pa-4 pt-0">
          <v-spacer />
          <v-btn variant="text" @click="deleteDialog = false">Cancel</v-btn>
          <v-btn color="error" variant="flat" :loading="store.loading" @click="executeDelete" data-testid="btn-confirm-delete">
            Delete
          </v-btn>
        </v-card-actions>
      </v-card>
    </v-dialog>
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue'
import { useRouter }      from 'vue-router'
import { useFlagsStore }  from '../stores/flagsStore.js'
import CreateFlagDialog   from '../components/CreateFlagDialog.vue'

const store  = useFlagsStore()
const router = useRouter()

const createDialog = ref(false)
const deleteDialog = ref(false)
const flagToDelete = ref(null)

const headers = [
  { title: 'Key',           key: 'key',          sortable: true  },
  { title: 'Description',   key: 'description',  sortable: false },
  { title: 'Default',       key: 'defaultValue', sortable: false },
  { title: 'Status',        key: 'isEnabled',    sortable: true  },
  { title: 'Rules',         key: 'rules',        sortable: false },
  { title: '',              key: 'actions',      sortable: false, align: 'end' },
]

onMounted(() => store.fetchFlags())

function navigateToFlag(key) {
  router.push({ name: 'flag-detail', params: { key } })
}

function confirmDelete(flag) {
  flagToDelete.value = flag
  deleteDialog.value = true
}

async function executeDelete() {
  await store.deleteFlag(flagToDelete.value.key)
  deleteDialog.value = false
}

function onFlagCreated(flag) {
  createDialog.value = false
  router.push({ name: 'flag-detail', params: { key: flag.key } })
}
</script>
