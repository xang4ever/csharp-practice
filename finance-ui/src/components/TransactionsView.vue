<script setup>
import { computed, onMounted, ref, watch } from 'vue';
import { expenseItemsApi, transactionsApi } from '../api';
import { currentMonthString, formatDate, formatMoney, todayString } from '../format';
import DayStickerBadge from './DayStickerBadge.vue';

const items = ref([]);
const transactions = ref([]);
const daySummary = ref(null);
const error = ref('');
const mode = ref('day');
const selectedDate = ref(todayString());
const selectedMonth = ref(currentMonthString());

const emptyForm = () => ({ date: todayString(), amount: null, comment: '', expenseItemId: '' });
const form = ref(emptyForm());
const editingTransaction = ref(null);
const isItemLocked = computed(() => {
  if (editingTransaction.value === null) {
    return false;
  }

  const current = items.value.find((item) => item.id === editingTransaction.value.expenseItemId);

  return current !== undefined && !current.isActive;
});
const selectableItems = computed(() => {
  if (isItemLocked.value) {
    return items.value.filter((item) => item.id === editingTransaction.value.expenseItemId);
  }

  return items.value.filter((item) => item.isActive);
});

const total = computed(() =>
  transactions.value.reduce((sum, transaction) => sum + transaction.amount, 0),
);

async function loadItems() {
  try {
    items.value = await expenseItemsApi.getAll();
  } catch (e) {
    error.value = e.message;
  }
}

async function loadTransactions() {
  error.value = '';
  daySummary.value = null;

  try {
    if (mode.value === 'day') {
      const [list, summary] = await Promise.all([
        transactionsApi.getAll({ date: selectedDate.value }),
        transactionsApi.getDaySummary(selectedDate.value),
      ]);

      transactions.value = list;
      daySummary.value = summary;
    } else if (mode.value === 'month') {
      const [year, month] = selectedMonth.value.split('-').map(Number);
      transactions.value = await transactionsApi.getAll({ year, month });
    } else {
      transactions.value = await transactionsApi.getAll();
    }
  } catch (e) {
    error.value = e.message;
  }
}

function startEdit(transaction) {
  editingTransaction.value = transaction;
  form.value = {
    date: transaction.date,
    amount: transaction.amount,
    comment: transaction.comment,
    expenseItemId: transaction.expenseItemId,
  };
}

function cancelEdit() {
  editingTransaction.value = null;
  form.value = emptyForm();
}

async function save() {
  error.value = '';

  const body = {
    date: form.value.date,
    amount: Number(form.value.amount),
    comment: form.value.comment,
    expenseItemId: Number(form.value.expenseItemId),
  };

  try {
    if (editingTransaction.value === null) {
      await transactionsApi.create(body);
    } else {
      await transactionsApi.update(editingTransaction.value.id, body);
    }

    cancelEdit();
    await loadTransactions();
  } catch (e) {
    error.value = e.message;
  }
}

async function remove(transaction) {
  if (!confirm('Удалить транзакцию?')) {
    return;
  }

  error.value = '';

  try {
    await transactionsApi.remove(transaction.id);
    await loadTransactions();
  } catch (e) {
    error.value = e.message;
  }
}

watch([mode, selectedDate, selectedMonth], loadTransactions);

onMounted(async () => {
  await loadItems();
  await loadTransactions();
});
</script>

<template>
  <section>
    <h2>Транзакции</h2>
    <p v-if="error" class="error">{{ error }}</p>

    <form class="card form" @submit.prevent="save">
      <h3>{{ editingTransaction === null ? 'Новая транзакция' : 'Изменение транзакции' }}</h3>

      <label>
        Дата
        <input v-model="form.date" type="date" required />
      </label>

      <label>
        Сумма, ₽
        <input v-model.number="form.amount" type="number" min="0.01" step="0.01" required />
      </label>

      <label>
        Статья расходов
        <select v-model.number="form.expenseItemId" :disabled="isItemLocked" required>
          <option disabled value="">Выберите статью</option>
          <option v-for="item in selectableItems" :key="item.id" :value="item.id">
            {{ item.name }} ({{ item.categoryName }})
          </option>
        </select>
      </label>
      <p v-if="isItemLocked" class="hint">Статья стала неактивной, её нельзя изменить в этой транзакции.</p>

      <label>
        Комментарий
        <input v-model.trim="form.comment" maxlength="200" placeholder="Купил продукты на неделю" />
      </label>

      <div class="actions">
        <button type="submit" class="primary">{{ editingTransaction === null ? 'Добавить' : 'Сохранить' }}</button>
        <button v-if="editingTransaction !== null" type="button" @click="cancelEdit">Отмена</button>
      </div>
    </form>

    <div class="card filters">
      <label class="radio">
        <input v-model="mode" type="radio" value="all" /> За всё время
      </label>
      <label class="radio">
        <input v-model="mode" type="radio" value="day" /> За день
      </label>
      <label class="radio">
        <input v-model="mode" type="radio" value="month" /> За месяц
      </label>

      <input v-if="mode === 'day'" v-model="selectedDate" type="date" />
      <input v-if="mode === 'month'" v-model="selectedMonth" type="month" />
    </div>

    <DayStickerBadge v-if="mode === 'day' && daySummary" :summary="daySummary" />

    <table class="card table">
      <thead>
        <tr>
          <th>Дата</th>
          <th>Статья</th>
          <th>Категория</th>
          <th>Комментарий</th>
          <th class="num">Сумма</th>
          <th></th>
        </tr>
      </thead>
      <tbody>
        <tr v-for="transaction in transactions" :key="transaction.id">
          <td>{{ formatDate(transaction.date) }}</td>
          <td>{{ transaction.expenseItemName }}</td>
          <td>{{ transaction.categoryName }}</td>
          <td>{{ transaction.comment }}</td>
          <td class="num">{{ formatMoney(transaction.amount) }}</td>
          <td class="row-actions">
            <button type="button" @click="startEdit(transaction)">Изменить</button>
            <button type="button" class="danger" @click="remove(transaction)">Удалить</button>
          </td>
        </tr>
        <tr v-if="transactions.length === 0">
          <td colspan="6" class="empty">Транзакций нет</td>
        </tr>
      </tbody>
      <tfoot v-if="transactions.length > 0">
        <tr>
          <td colspan="4">Итого</td>
          <td class="num">{{ formatMoney(total) }}</td>
          <td></td>
        </tr>
      </tfoot>
    </table>
  </section>
</template>