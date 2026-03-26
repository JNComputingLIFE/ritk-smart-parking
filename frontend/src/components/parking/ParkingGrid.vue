<template>
  <div class="d-flex justify-center ga-4 parking-grid-layout">
    <div class="building-side">
      <div v-for="n in 20" :key="n" class="window-dot"></div>
    </div>

    <div v-for="lane in [leftLane, rightLane]" :key="lane.id" class="lane">
      <ParkingGate type="ENTRY" direction="down" />

      <div v-for="(item, idx) in lane.items" :key="idx">
        <ParkingTree v-if="item.name === 'TREE'" />
        <ParkingSpaceCard v-else :spot="item" />
      </div>

      <ParkingGate type="EXIT" direction="up" />
    </div>

    <div class="road-side">
      <div v-for="n in 40" :key="n" class="road-dash"></div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { computed } from 'vue';
import ParkingSpaceCard from './ParkingSpaceCard.vue';
import ParkingTree from './ParkingTree.vue';
import ParkingGate from './ParkingGate.vue';

const props = defineProps<{ spots: any[] }>();

const leftLane = computed(() => ({
  id: 'L',
  items: props.spots.slice(0, props.spots.findIndex(s => s.id === 26))
}));

const rightLane = computed(() => ({
  id: 'R',
  items: props.spots.slice(props.spots.findIndex(s => s.id === 26))
}));
</script>

<style scoped>
.lane {
  width: 145px; /* Increased width for the chunky buttons */
  display: flex;
  flex-direction: column;
}

.building-side {
  width: 35px;
  background-color: #FFCC80;
  border-radius: 8px;
  display: flex;
  flex-direction: column;
  align-items: center;
  padding: 20px 0;
}

.window-dot {
  width: 12px;
  height: 12px;
  background: white;
  opacity: 0.5;
  border-radius: 2px;
  margin-bottom: 25px;
}

.road-side {
  width: 35px;
  background-color: #F5F5F5;
  border-left: 2px dashed #E0E0E0;
}
</style>