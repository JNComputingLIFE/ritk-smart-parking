<template>
  <v-card
      :color="space.status === 'free' ? 'green lighten-1' : 'red lighten-1'"
      :class="isAdmin ? 'hover-opacity cursor-pointer' : ''"
      class="pa-2 text-center"
      @click="$emit('click')"
  >
    <span class="white--text font-weight-bold">{{ space.name }}</span>
  </v-card>
</template>

<script setup>
const props = defineProps({
  space: Object,
  isAdmin: Boolean
})
</script>

<style scoped>
.hover-opacity:hover {
  opacity: 0.8;
}
.cursor-pointer {
  cursor: pointer;
}
</style>