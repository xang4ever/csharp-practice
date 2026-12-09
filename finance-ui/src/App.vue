<script setup>
import { ref } from 'vue';
import TransactionsView from './components/TransactionsView.vue';
import ExpenseItemsView from './components/ExpenseItemsView.vue';
import CategoriesView from './components/CategoriesView.vue';

const tabs = [
  { id: 'transactions', title: 'Транзакции' },
  { id: 'items', title: 'Статьи расходов' },
  { id: 'categories', title: 'Категории' },
];

const activeTabId = ref('transactions');
</script>

<template>
  <div class="app">
    <header class="app-header">
      <h1>Учёт личных финансов</h1>
      <nav class="tabs">
        <button
          v-for="tab in tabs"
          :key="tab.id"
          type="button"
          :class="{ active: tab.id === activeTabId }"
          @click="activeTabId = tab.id"
        >
          {{ tab.title }}
        </button>
      </nav>
    </header>

    <main>
      <TransactionsView v-if="activeTabId === 'transactions'" />
      <ExpenseItemsView v-else-if="activeTabId === 'items'" />
      <CategoriesView v-else />
    </main>
  </div>
</template>