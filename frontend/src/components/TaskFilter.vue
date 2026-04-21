<script setup>
import { computed } from 'vue'

const props = defineProps({
  status: { type: String, default: '' },
  text: { type: String, default: '' },
})

const emit = defineEmits(['update:status', 'update:text', 'search'])

const statusOptions = [
  { value: '', label: 'Todos' },
  { value: 'Pending', label: 'Pendente' },
  { value: 'InProgress', label: 'Em andamento' },
  { value: 'Completed', label: 'Concluído' },
]

const statusModel = computed({
  get: () => props.status,
  set: (value) => emit('update:status', value),
})

const textModel = computed({
  get: () => props.text,
  set: (value) => emit('update:text', value),
})

function onSearch() {
  emit('search')
}
</script>

<template>
  <div class="filter">
    <label class="field">
      <span>Status</span>
      <select v-model="statusModel">
        <option v-for="opt in statusOptions" :key="opt.value" :value="opt.value">
          {{ opt.label }}
        </option>
      </select>
    </label>

    <label class="field">
      <span>Busca</span>
      <input v-model="textModel" type="text" placeholder="título ou descrição" @keyup.enter="onSearch" />
    </label>

    <button class="btn" type="button" @click="onSearch">Buscar</button>
  </div>
</template>

<style scoped>
.filter {
  display: grid;
  grid-template-columns: 220px 1fr 140px;
  gap: 14px;
  align-items: end;
  border: 1px solid var(--border);
  border-radius: 14px;
  background: var(--bg);
  padding: 14px;
  box-shadow: var(--shadow);
}

@media (max-width: 720px) {
  .filter {
    grid-template-columns: 1fr;
    align-items: stretch;
  }
}

.field {
  display: grid;
  gap: 6px;
}

.field > span {
  font-size: 12px;
  opacity: 0.9;
}

select,
input {
  padding: 10px 12px;
  border: 1px solid var(--border);
  border-radius: 8px;
  background: var(--bg);
  color: var(--text-h);
  outline: none;
}

select:focus,
input:focus {
  border-color: rgba(29, 78, 216, 0.45);
  box-shadow: 0 0 0 3px rgba(29, 78, 216, 0.12);
}

.btn {
  padding: 10px 12px;
  border-radius: 8px;
  border: 1px solid rgba(29, 78, 216, 0.25);
  background: var(--primary);
  color: white;
  cursor: pointer;
  font-weight: 600;
}

.btn:hover {
  filter: brightness(1.03);
}

.btn:active {
  transform: translateY(1px);
}
</style>
