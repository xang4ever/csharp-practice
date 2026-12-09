<script setup>
import { computed } from 'vue';
import { formatMoney } from '../format';

const props = defineProps({
  summary: { type: Object, required: true },
});

const stickers = {
  Green: { className: 'sticker-green', title: 'Экономный день', hint: 'Траты меньше 500 ₽' },
  Yellow: { className: 'sticker-yellow', title: 'Обычные траты', hint: 'Траты от 500 до 2000 ₽' },
  Red: { className: 'sticker-red', title: 'Затратный день', hint: 'Траты больше 2000 ₽' },
};

const sticker = computed(() => stickers[props.summary.sticker]);
</script>

<template>
  <div class="sticker" :class="sticker.className">
    <strong>{{ sticker.title }}</strong>
    <span>Потрачено: {{ formatMoney(summary.totalAmount) }} (операций: {{ summary.transactionsCount }})</span>
    <small>{{ sticker.hint }}</small>
  </div>
</template>