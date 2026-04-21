<script setup>
import { onBeforeUnmount, onMounted, reactive, ref, watch } from 'vue'
import TaskFilter from '../components/TaskFilter.vue'
import TaskForm from '../components/TaskForm.vue'
import TaskList from '../components/TaskList.vue'
import { taskService } from '../services/taskService'

const state = reactive({
  status: '',
  text: '',
  page: 1,
  pageSize: 10,
})

const tasks = ref([])
const total = ref(0)
const loading = ref(false)
const saving = ref(false)
const error = ref('')
const formMode = ref('create')
const formTask = ref(null)
const editingId = ref(null)
const isEditModalOpen = ref(false)
const createFormKey = ref(0)

async function load(options = { adjustPage: true }) {
  loading.value = true
  error.value = ''

  try {
    const result = await taskService.list({
      status: state.status,
      text: state.text,
      page: state.page,
      pageSize: state.pageSize,
    })

    tasks.value = result.data ?? []
    total.value = result.total ?? 0

    const maxPage = Math.max(1, Math.ceil(total.value / state.pageSize))
    if (options.adjustPage !== false && state.page > maxPage) {
      state.page = maxPage
      await load({ adjustPage: false })
      return
    }
  } catch (e) {
    error.value = toMessage(e)
  } finally {
    loading.value = false
  }
}

function onSearch() {
  state.page = 1
  load()
}

function onChangePage(page) {
  state.page = page
  load()
}

function onNewTask() {
  formMode.value = 'create'
  formTask.value = null
  editingId.value = null
}

function onEditTask(task) {
  formMode.value = 'edit'
  formTask.value = { ...task }
  editingId.value = task.id
  isEditModalOpen.value = true
}

function onCancel() {
  if (formMode.value !== 'edit') {
    createFormKey.value += 1
    return
  }

  if (formMode.value === 'edit') {
    const confirmed = window.confirm('Deseja realmente cancelar a edição? As alterações não salvas serão descartadas.')
    if (!confirmed) return
  }

  isEditModalOpen.value = false
  onNewTask()
}

async function onSave(payload) {
  if (formMode.value === 'edit') {
    const confirmed = window.confirm('Deseja realmente atualizar esta tarefa?')
    if (!confirmed) return
  }

  saving.value = true
  error.value = ''

  try {
    if (formMode.value === 'edit') {
      await taskService.update(payload.id, {
        title: payload.title,
        description: payload.description,
        status: payload.status,
      })
    } else {
      await taskService.create({
        title: payload.title,
        description: payload.description,
      })
      createFormKey.value += 1
    }

    onNewTask()
    isEditModalOpen.value = false
    await load()
  } catch (e) {
    error.value = toMessage(e)
  } finally {
    saving.value = false
  }
}

async function onDeleteTask(task) {
  error.value = ''

  const isCompleted = task.status === 'Completed'
  if (isCompleted) {
    error.value = 'Tarefas concluídas não podem ser excluídas.'
    return
  }

  const message = 'Deseja realmente excluir esta tarefa?'

  const confirmed = window.confirm(message)
  if (!confirmed) return

  try {
    await taskService.remove(task.id)
    await load()
  } catch (e) {
    error.value = toMessage(e)
  }
}

function toMessage(e) {
  const userMessage = e?.userMessage
  if (userMessage) return userMessage

  const apiTitle = e?.response?.data?.title
  if (apiTitle) return apiTitle
  return e?.message || 'Erro ao comunicar com a API.'
}

onMounted(() => {
  load()
})

function onKeydown(e) {
  if (e.key === 'Escape' && isEditModalOpen.value) {
    onCancel()
  }
}

watch(isEditModalOpen, (open) => {
  if (open) window.addEventListener('keydown', onKeydown)
  else window.removeEventListener('keydown', onKeydown)
})

onBeforeUnmount(() => {
  window.removeEventListener('keydown', onKeydown)
})
</script>

<template>
  <div class="page">
    <header class="top">
      <div>
        <h1>Gestão de Tarefas</h1>
      </div>
    </header>

    <section class="section">
      <TaskFilter v-model:status="state.status" v-model:text="state.text" @search="onSearch" />
    </section>

    <section class="grid">
      <div class="left">
        <TaskList
          :tasks="tasks"
          :loading="loading"
          :error="error"
          :page="state.page"
          :pageSize="state.pageSize"
          :total="total"
          :editingId="editingId"
          @edit="onEditTask"
          @delete="onDeleteTask"
          @changePage="onChangePage"
        />
      </div>
      <div class="right">
        <TaskForm :key="createFormKey" :mode="'create'" :modelValue="null" :saving="saving" @save="onSave" @cancel="onCancel" />
      </div>
    </section>
  </div>

  <teleport to="body">
    <div v-if="isEditModalOpen" class="modal-overlay" @click.self="onCancel">
      <div class="modal" role="dialog" aria-modal="true" aria-label="Editar tarefa">
        <div class="modal-header">
          <div class="modal-title">
            <div class="modal-kicker">Tarefas</div>
            <div class="modal-heading">Editar tarefa</div>
          </div>
          <button class="icon-btn" type="button" aria-label="Fechar" @click="onCancel">×</button>
        </div>

        <div class="modal-body">
          <TaskForm :mode="'edit'" :modelValue="formTask" :saving="saving" @save="onSave" @cancel="onCancel" />
        </div>
      </div>
    </div>
  </teleport>
</template>

<style scoped>
.page {
  max-width: 1200px;
  margin: 0 auto;
  padding: 26px 18px 44px;
}

.top {
  display: flex;
  justify-content: space-between;
  align-items: center;
  gap: 16px;
  margin-bottom: 16px;
  padding: 16px 18px;
  border: 1px solid var(--border);
  border-radius: 14px;
  background: var(--bg);
  box-shadow: var(--shadow);
}

.subtitle {
  margin-top: 6px;
  font-size: 13px;
  opacity: 0.85;
}

.section {
  margin-bottom: 16px;
}

.grid {
  display: grid;
  grid-template-columns: 1.8fr 1fr;
  gap: 18px;
}

@media (max-width: 900px) {
  .grid {
    grid-template-columns: 1fr;
  }
}

.modal-overlay {
  position: fixed;
  inset: 0;
  background: rgba(15, 23, 42, 0.55);
  display: grid;
  place-items: center;
  padding: 18px;
  z-index: 50;
}

.modal {
  width: min(720px, 100%);
  border-radius: 16px;
  background: var(--bg);
  border: 1px solid var(--border);
  box-shadow: var(--shadow);
}

.modal-header {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 12px;
  padding: 14px 16px;
  border-bottom: 1px solid var(--border);
}

.modal-kicker {
  font-size: 11px;
  letter-spacing: 0.3px;
  text-transform: uppercase;
  opacity: 0.75;
}

.modal-heading {
  font-size: 16px;
  font-weight: 700;
  color: var(--text-h);
  margin-top: 2px;
}

.modal-body {
  padding: 14px 16px 16px;
}

.icon-btn {
  width: 34px;
  height: 34px;
  border-radius: 10px;
  border: 1px solid var(--border);
  background: rgba(241, 245, 249, 0.7);
  color: var(--text-h);
  cursor: pointer;
  font-size: 20px;
  line-height: 0;
}

.icon-btn:hover {
  filter: brightness(1.02);
}

.icon-btn:active {
  transform: translateY(1px);
}
</style>
