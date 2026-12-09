<script setup>
import { computed, onMounted, ref } from 'vue';
import { categoriesApi, expenseItemsApi } from '../api';

const categories = ref([]);
const items = ref([]);
const error = ref('');
const editingId = ref(null);
const filterCategoryId = ref('');

const emptyForm = () => ({ name: '', categoryId: '', isActive: true });
const form = ref(emptyForm());

const visibleItems = computed(() => {
  if (filterCategoryId.value === '') {
    return items.value;
  }

  return items.value.filter((item) => item.categoryId === filterCategoryId.value);
});

async function load() {
  error.value = '';

  try {
    [categories.value, items.value] = await Promise.all([
      categoriesApi.getAll(),
      expenseItemsApi.getAll(),
    ]);
  } catch (e) {
    error.value = e.message;
  }
}

function startEdit(item) {
  editingId.value = item.id;
  form.value = { name: item.name, categoryId: item.categoryId, isActive: item.isActive };
}

function cancelEdit() {
  editingId.value = null;
  form.value = emptyForm();
}

async function save() {
  error.value = '';

  const body = {
    name: form.value.name,
    categoryId: Number(form.value.categoryId),
    isActive: form.value.isActive,
  };

  try {
    if (editingId.value === null) {
      await expenseItemsApi.create(body);
    } else {
      await expenseItemsApi.update(editingId.value, body);
    }

    cancelEdit();
    await load();
  } catch (e) {
    error.value = e.message;
  }
}

async function remove(item) {
  if (!confirm(`Удалить статью «${item.name}»?`)) {
    return;
  }

  error.value = '';

  try {
    await expenseItemsApi.remove(item.id);
    await load();
  } catch (e) {
    error.value = e.message;
  }
}

onMounted(load);
</script>

<template>
  <section>
    <h2>Статьи расходов</h2>
    <p v-if="error" class="error">{{ error }}</p>

    <form class="card form" @submit.prevent="save">
      <h3>{{ editingId === null ? 'Новая статья' : 'Изменение статьи' }}</h3>

      <label>
        Название
        <input v-model.trim="form.name" maxlength="100" required placeholder="Обед в столовой" />
      </label>

      <label>
        Категория
        <select v-model.number="form.categoryId" required>
          <option disabled value="">Выберите категорию</option>
          <option v-for="category in categories" :key="category.id" :value="category.id">
            {{ category.name }}
          </option>
        </select>
      </label>

      <label class="checkbox">
        <input v-model="form.isActive" type="checkbox" />
        Активная (используется сейчас)
      </label>

      <div class="actions">
        <button type="submit" class="primary">{{ editingId === null ? 'Добавить' : 'Сохранить' }}</button>
        <button v-if="editingId !== null" type="button" @click="cancelEdit">Отмена</button>
      </div>
    </form>

    <div class="card filters">
      <label>
        Фильтр по категории
        <select v-model.number="filterCategoryId">
          <option value="">Все категории</option>
          <option v-for="category in categories" :key="category.id" :value="category.id">
            {{ category.name }}
          </option>
        </select>
      </label>
    </div>

    <table class="card table">
      <thead>
        <tr>
          <th>Название</th>
          <th>Категория</th>
          <th>Активная</th>
          <th></th>
        </tr>
      </thead>
      <tbody>
        <tr v-for="item in visibleItems" :key="item.id" :class="{ inactive: !item.isActive }">
          <td>{{ item.name }}</td>
          <td>{{ item.categoryName }}</td>
          <td>{{ item.isActive ? 'Да' : 'Нет' }}</td>
          <td class="row-actions">
            <button type="button" @click="startEdit(item)">Изменить</button>
            <button type="button" class="danger" @click="remove(item)">Удалить</button>
          </td>
        </tr>
        <tr v-if="visibleItems.length === 0">
          <td colspan="4" class="empty">Статей пока нет</td>
        </tr>
      </tbody>
    </table>
  </section>
</template>