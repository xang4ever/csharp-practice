<script setup>
import { onMounted, ref } from 'vue';
import { categoriesApi } from '../api';
import { formatMoney } from '../format';

const categories = ref([]);
const error = ref('');
const editingId = ref(null);

const emptyForm = () => ({ name: '', monthlyBudget: 0, isActive: true });
const form = ref(emptyForm());

async function load() {
  error.value = '';

  try {
    categories.value = await categoriesApi.getAll();
  } catch (e) {
    error.value = e.message;
  }
}

function startEdit(category) {
  editingId.value = category.id;
  form.value = {
    name: category.name,
    monthlyBudget: category.monthlyBudget,
    isActive: category.isActive,
  };
}

function cancelEdit() {
  editingId.value = null;
  form.value = emptyForm();
}

async function save() {
  error.value = '';

  const body = {
    name: form.value.name,
    monthlyBudget: Number(form.value.monthlyBudget),
    isActive: form.value.isActive,
  };

  try {
    if (editingId.value === null) {
      await categoriesApi.create(body);
    } else {
      await categoriesApi.update(editingId.value, body);
    }

    cancelEdit();
    await load();
  } catch (e) {
    error.value = e.message;
  }
}

async function remove(category) {
  if (!confirm(`Удалить категорию «${category.name}»?`)) {
    return;
  }

  error.value = '';

  try {
    await categoriesApi.remove(category.id);
    await load();
  } catch (e) {
    error.value = e.message;
  }
}

onMounted(load);
</script>

<template>
  <section>
    <h2>Категории расходов</h2>
    <p v-if="error" class="error">{{ error }}</p>

    <form class="card form" @submit.prevent="save">
      <h3>{{ editingId === null ? 'Новая категория' : 'Изменение категории' }}</h3>

      <label>
        Название
        <input v-model.trim="form.name" maxlength="100" required placeholder="Кафе и рестораны" />
      </label>

      <label>
        Бюджет на месяц, ₽
        <input v-model.number="form.monthlyBudget" type="number" min="0" step="0.01" required />
      </label>

      <label class="checkbox">
        <input v-model="form.isActive" type="checkbox" />
        Активная (учитывается в бюджете)
      </label>

      <div class="actions">
        <button type="submit" class="primary">{{ editingId === null ? 'Добавить' : 'Сохранить' }}</button>
        <button v-if="editingId !== null" type="button" @click="cancelEdit">Отмена</button>
      </div>
    </form>

    <table class="card table">
      <thead>
        <tr>
          <th>Название</th>
          <th>Бюджет на месяц</th>
          <th>Активная</th>
          <th></th>
        </tr>
      </thead>
      <tbody>
        <tr v-for="category in categories" :key="category.id" :class="{ inactive: !category.isActive }">
          <td>{{ category.name }}</td>
          <td>{{ formatMoney(category.monthlyBudget) }}</td>
          <td>{{ category.isActive ? 'Да' : 'Нет' }}</td>
          <td class="row-actions">
            <button type="button" @click="startEdit(category)">Изменить</button>
            <button type="button" class="danger" @click="remove(category)">Удалить</button>
          </td>
        </tr>
        <tr v-if="categories.length === 0">
          <td colspan="4" class="empty">Категорий пока нет</td>
        </tr>
      </tbody>
    </table>
  </section>
</template>