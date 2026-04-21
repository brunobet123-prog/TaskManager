<script setup>
import { computed, reactive, watch } from 'vue'

const props = defineProps({
  modelValue: { type: Object, default: null },
  mode: { type: String, required: true },
  saving: { type: Boolean, default: false },
})

const emit = defineEmits(['update:modelValue', 'save', 'cancel'])

const statusOptions = [
  { value: 'Pending', label: 'Pendente' },
  { value: 'InProgress', label: 'Em andamento' },
  { value: 'Completed', label: 'Concluído' },
]

const form = reactive({
  id: null,
  title: '',
  description: '',
  status: 'Pending',
})

watch(
  () => props.modelValue,
  (value) => {
    if (!value) {
      form.id = null
      form.title = ''
      form.description = ''
      form.status = 'Pending'
      return
    }

    form.id = value.id ?? null
    form.title = value.title ?? ''
    form.description = value.description ?? ''
    form.status = value.status ?? 'Pending'
  },
  { immediate: true }
)

const title = computed(() => (props.mode === 'edit' ? 'Editar tarefa' : 'Nova tarefa'))
const buttonLabel = computed(() => (props.mode === 'edit' ? 'Atualizar' : 'Criar'))

const validation = computed(() => {
  const errors = {}

  const normalizedTitle = (form.title ?? '').trim()
  if (!normalizedTitle) {
    errors.title = 'Título é obrigatório.'
  } else if (normalizedTitle.length > 150) {
    errors.title = 'Título deve ter no máximo 150 caracteres.'
  }

  const description = form.description ?? ''
  if (description && description.length > 2000) {
    errors.description = 'Descrição deve ter no máximo 2000 caracteres.'
  }

  return errors
})

const canSave = computed(() => Object.keys(validation.value).length === 0)

function onSave() {
  if (!canSave.value) return

  emit('save', {
    id: form.id,
    title: form.title?.trim(),
    description: form.description,
    status: form.status,
  })
}
</script>

<template>
  <div class="card">
    <div class="header">
      <h2>{{ title }}</h2>
    </div>

    <div class="grid">
      <label class="field">
        <span>Título</span>
        <input v-model="form.title" type="text" placeholder="Ex: Corrigir bug" maxlength="150" />
        <small v-if="validation.title" class="error">{{ validation.title }}</small>
      </label>

      <label class="field">
        <span>Descrição</span>
        <textarea v-model="form.description" rows="3" placeholder="Opcional" maxlength="2000"></textarea>
        <small v-if="validation.description" class="error">{{ validation.description }}</small>
      </label>

      <label v-if="mode === 'edit'" class="field">
        <span>Status</span>
        <select v-model="form.status">
          <option v-for="opt in statusOptions" :key="opt.value" :value="opt.value">
            {{ opt.label }}
          </option>
        </select>
      </label>
    </div>

    <div class="actions">
      <button class="btn" type="button" @click="emit('cancel')">Cancelar</button>
      <button class="btn primary" type="button" :disabled="saving || !canSave" @click="onSave">
        {{ saving ? 'Salvando...' : buttonLabel }}
      </button>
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
  padding-bottom: 12px;
  margin-bottom: 14px;
  border-bottom: 1px solid var(--border);
}

.grid {
  display: grid;
  gap: 12px;
}

.field {
  display: grid;
  gap: 6px;
}

.field > span {
  font-size: 12px;
  opacity: 0.8;
}

input,
textarea,
select {
  padding: 10px 12px;
  border: 1px solid var(--border);
  border-radius: 8px;
  background: var(--bg);
  color: var(--text-h);
  outline: none;
}

input:focus,
textarea:focus,
select:focus {
  border-color: rgba(29, 78, 216, 0.45);
  box-shadow: 0 0 0 3px rgba(29, 78, 216, 0.12);
}

textarea {
  resize: vertical;
}

.actions {
  display: flex;
  justify-content: flex-end;
  gap: 10px;
  margin-top: 12px;
}

.btn {
  padding: 10px 12px;
  border-radius: 8px;
  border: 1px solid var(--border);
  background: rgba(241, 245, 249, 0.6);
  color: var(--text-h);
  cursor: pointer;
  font-weight: 600;
}

.btn.primary {
  background: var(--primary);
  color: white;
  border-color: transparent;
}

.btn:hover {
  filter: brightness(1.02);
}

.btn:active {
  transform: translateY(1px);
}

.btn:disabled {
  opacity: 0.6;
  cursor: not-allowed;
}

.error {
  color: var(--danger);
  font-size: 12px;
}
</style>
