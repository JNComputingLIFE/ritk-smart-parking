<template>
  <div class="d-flex flex-column align-center my-2">
    <v-icon color="orange darken-2" size="28">
      {{ type === 'entry' ? 'mdi-arrow-down-bold' : 'mdi-arrow-up-bold' }}
    </v-icon>
    <span class="text-caption font-weight-bold text-uppercase">{{ type }}</span>
  </div>
</template>

<script setup>
const props = defineProps({ type: String })
</script>