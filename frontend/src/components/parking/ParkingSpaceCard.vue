<template>
  <div v-if="spot && spot.status" class="spot-wrapper">
    <div
        :class="['parking-button', spot.status === 'Available' ? 'is-free' : 'is-busy']"
        @click="$emit('click', spot)"
    >
      {{ spot.name }}
    </div>
  </div>
</template>

<script setup lang="ts">
defineProps<{ spot: any }>();
defineEmits(['click']);
</script>

<style scoped>
.spot-wrapper {
  padding: 4px 0;
  width: 100%;
}

.parking-button {
  /* Size and Shape - Matching the "Chunky" 2nd image look */
  width: 100%;
  height: 55px;
  border: 2.5px solid #000; /* Bold black border */
  border-radius: 12px;

  /* Text Style */
  display: flex;
  align-items: center;
  justify-content: center;
  font-weight: 900;
  font-size: 1.3rem;
  color: white;

  cursor: pointer;
  transition: transform 0.1s ease;
}

.parking-button:active {
  transform: scale(0.96);
}

.is-free { background-color: #58c160; } /* Green from image 2 */
.is-busy { background-color: #d85145; } /* Red from image 2 */
</style>