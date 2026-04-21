<script setup>
const props = defineProps({
  tasks: { type: Array, default: () => [] },
  loading: { type: Boolean, default: false },
  error: { type: String, default: '' },
  page: { type: Number, required: true },
  pageSize: { type: Number, required: true },
  total: { type: Number, required: true },
  editingId: { type: Number, default: null },
})

const emit = defineEmits(['edit', 'delete', 'changePage'])

const statusLabel = {
  Pending: 'Pendente',
  InProgress: 'Em andamento',
  Completed: 'Concluído',
}

function totalPages() {
  return Math.max(1, Math.ceil((props.total || 0) / props.pageSize))
}

function canPrev() {
  return props.page > 1
}

function canNext() {
  return props.page < totalPages()
}

function prev() {
  if (!canPrev()) return
  emit('changePage', props.page - 1)
}

function next() {
  if (!canNext()) return
  emit('changePage', props.page + 1)
}
</script>

<template>
  <div class="card">
    <div class="header">
      <h2>Tarefas</h2>
      <div class="meta">
        <span v-if="loading">Carregando...</span>
        <span v-else>{{ total }} total</span>
      </div>
    </div>

    <div v-if="error" class="error">{{ error }}</div>

    <div v-if="!loading && tasks.length === 0" class="empty">Nenhuma tarefa encontrada.</div>

    <div v-if="tasks.length > 0" class="table-wrap">
      <table class="table">
        <thead>
          <tr>
            <th>Título</th>
            <th>Status</th>
            <th>Criada em</th>
            <th>Concluída em</th>
            <th class="actions"></th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="t in tasks" :key="t.id" :class="{ editing: editingId === t.id }">
            <td class="title">
              <div class="t-title">{{ t.title }}</div>
              <div v-if="t.description" class="t-desc">{{ t.description }}</div>
            </td>
            <td>
              <span class="badge" :data-status="t.status">{{ statusLabel[t.status] ?? t.status }}</span>
            </td>
            <td>{{ new Date(t.createdAt).toLocaleString() }}</td>
            <td>
              <span v-if="t.completedAt">{{ new Date(t.completedAt).toLocaleString() }}</span>
              <span v-else>-</span>
            </td>
            <td class="actions">
              <button class="btn primary" type="button" @click="emit('edit', t)">Editar</button>
              <button
                class="btn danger"
                type="button"
                :disabled="t.status === 'Completed'"
                @click="emit('delete', t)"
              >
                Excluir
              </button>
            </td>
          </tr>
        </tbody>
      </table>
    </div>

    <div class="pager">
      <button class="btn" type="button" :disabled="!canPrev()" @click="prev">Anterior</button>
      <div class="page">
        Página {{ page }} de {{ totalPages() }}
      </div>
      <button class="btn" type="button" :disabled="!canNext()" @click="next">Próxima</button>
    </div>
  </div>
</template>

<style scoped>
.card {
  border: 1px solid var(--border);
  border-radius: 14px;
  background: var(--bg);
  padding: 16px;
  box-shadow: var(--shadow);
}

.header {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 12px;
  margin-bottom: 12px;
}

.meta {
  opacity: 0.8;
  font-size: 12px;
}

.error {
  color: var(--danger);
  background: var(--danger-bg);
  border: 1px solid var(--danger-border);
  border-radius: 8px;
  padding: 10px 12px;
  margin-bottom: 12px;
}

.empty {
  opacity: 0.8;
  padding: 20px 0;
}

.table-wrap {
  overflow: auto;
  border: 1px solid var(--border);
  border-radius: 12px;
}

.table {
  width: 100%;
  border-collapse: collapse;
  min-width: 780px;
}

th,
td {
  text-align: left;
  padding: 12px 10px;
  border-top: 1px solid var(--border);
  vertical-align: top;
  font-size: 13px;
  color: var(--text-h);
}

th {
  position: sticky;
  top: 0;
  background: var(--code-bg);
  backdrop-filter: blur(8px);
  font-size: 12px;
  letter-spacing: 0.2px;
  text-transform: uppercase;
  color: var(--text);
}

tbody tr:hover td {
  background: var(--social-bg);
}

.editing td {
  background-color: rgba(29, 78, 216, 0.06);
}

.editing td:first-child {
  border-left: 3px solid var(--primary);
}

th.actions,
td.actions {
  width: 200px;
  text-align: right;
}

.title .t-title {
  font-weight: 600;
}

.title .t-desc {
  opacity: 0.75;
  margin-top: 4px;
  font-size: 13px;
}

.badge {
  display: inline-flex;
  padding: 6px 10px;
  border-radius: 999px;
  border: 1px solid var(--border);
  font-size: 12px;
  font-weight: 600;
}

.badge[data-status='Pending'] {
  background: rgba(59, 130, 246, 0.12);
  border-color: rgba(59, 130, 246, 0.25);
}

.badge[data-status='InProgress'] {
  background: rgba(245, 158, 11, 0.12);
  border-color: rgba(245, 158, 11, 0.25);
}

.badge[data-status='Completed'] {
  background: rgba(16, 185, 129, 0.12);
  border-color: rgba(16, 185, 129, 0.25);
}

.btn {
  padding: 8px 10px;
  border-radius: 8px;
  border: 1px solid var(--border);
  background: rgba(241, 245, 249, 0.6);
  color: var(--text-h);
  cursor: pointer;
  font-weight: 600;
}

.btn:disabled {
  opacity: 0.5;
  cursor: not-allowed;
}

.btn:hover {
  filter: brightness(1.02);
}

.btn:active {
  transform: translateY(1px);
}

.btn.primary {
  background: var(--primary);
  border-color: rgba(29, 78, 216, 0.25);
  color: white;
}

.btn.danger {
  background: rgba(220, 38, 38, 0.08);
  border-color: rgba(220, 38, 38, 0.22);
  color: var(--danger);
}

.pager {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 12px;
  border-top: 1px solid var(--border);
  padding-top: 12px;
  margin-top: 12px;
}

.page {
  font-size: 12px;
  opacity: 0.8;
}
</style>
