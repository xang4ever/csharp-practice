const moneyFormatter = new Intl.NumberFormat('ru-RU', {
  style: 'currency',
  currency: 'RUB',
});

export function formatMoney(value) {
  return moneyFormatter.format(value);
}

// Дата приходит с сервера в виде 2026-12-09.
export function formatDate(value) {
  return new Date(`${value}T00:00:00`).toLocaleDateString('ru-RU');
}

// Сегодняшняя дата по местному времени в формате для input type="date".
export function todayString() {
  const now = new Date();
  const month = String(now.getMonth() + 1).padStart(2, '0');
  const day = String(now.getDate()).padStart(2, '0');

  return `${now.getFullYear()}-${month}-${day}`;
}

// Текущий месяц в формате для input type="month".
export function currentMonthString() {
  return todayString().slice(0, 7);
}