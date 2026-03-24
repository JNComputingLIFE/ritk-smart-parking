<template>
  <div class="d-flex justify-center ga-4 parking-layout-container">
    <div class="uni-boundary d-flex flex-column align-center py-4">
      <div v-for="n in 30" :key="`window-${n}`" class="window-dot mb-4"></div>
    </div>

    <div class="parking-lane">
      <div class="text-overline font-weight-black">ENTRY</div>
      <v-icon icon="mdi-arrow-down" color="orange-darken-2" class="mb-2" />

      <div v-for="spot in leftSpots" :key="spot.id" class="spot-wrapper">
        <div
            :class="['parking-spot', spot.status?.toLowerCase() === 'available' ? 'is-free' : 'is-occupied']"
            @click="$emit('spot-click', spot)"
        >
          {{ spot.name }}
        </div>
        <v-icon
            v-if="[2, 9, 12, 13, 15].includes(spot.id)"
            icon="mdi-tree-outline"
            color="green-darken-2"
            class="my-1"
        />
      </div>

      <v-icon icon="mdi-arrow-down" color="orange-darken-2" class="mt-2" />
      <div class="text-overline font-weight-black">EXIT</div>
    </div>

    <div class="parking-lane">
      <div class="text-overline font-weight-black">ENTRY</div>
      <v-icon icon="mdi-arrow-down" color="orange-darken-2" class="mb-2" />

      <div v-for="spot in rightSpots" :key="spot.id" class="spot-wrapper">
        <div
            :class="['parking-spot', spot.status?.toLowerCase() === 'available' ? 'is-free' : 'is-occupied']"
            @click="$emit('spot-click', spot)"
        >
          {{ spot.name }}
        </div>
        <v-icon
            v-if="[28, 32, 37, 41, 43, 46].includes(spot.id)"
            icon="mdi-tree-outline"
            color="green-darken-2"
            class="my-1"
        />
      </div>

      <v-icon icon="mdi-arrow-down" color="orange-darken-2" class="mt-2" />
      <div class="text-overline font-weight-black">EXIT</div>
    </div>

    <div class="street-indicator d-flex flex-column align-center">
      <div v-for="n in 60" :key="`dash-${n}`" class="road-dash mb-2"></div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { computed } from 'vue';

interface Spot {
  id: number;
  name: string;
  status: string;
}

const props = defineProps<{
  spots: Spot[]
}>();

defineEmits(['spot-click']);

const leftSpots = computed(() =>
    props.spots.filter(s => s.id <= 25).sort((a, b) => a.id - b.id)
);
const rightSpots = computed(() =>
    props.spots.filter(s => s.id > 25).sort((a, b) => a.id - b.id)
);
</script>

<style scoped>
.parking-layout-container {
  min-height: 1000px;
  padding-bottom: 50px;
  background-color: white;
}

/* University Building Side */
.uni-boundary {
  width: 35px;
  background-color: #FFE0B2;
  border-radius: 8px;
}
.window-dot {
  width: 12px;
  height: 12px;
  background-color: rgba(255, 255, 255, 0.7);
  border-radius: 2px;
}

/* Road Indicator Side */
.street-indicator {
  width: 35px;
  background-color: #F5F5F5;
  border-left: 1px solid #E0E0E0;
}
.road-dash {
  width: 2px;
  height: 20px;
  background-color: #BDBDBD;
}

/* Lane & Spot Styling */
.parking-lane {
  width: 120px;
  display: flex;
  flex-direction: column;
  align-items: center;
}
.spot-wrapper {
  display: flex;
  flex-direction: column;
  align-items: center;
  width: 100%;
}

.parking-spot {
  width: 90%;
  height: 50px;
  border: 2px solid #000;
  border-radius: 8px;
  display: flex;
  align-items: center;
  justify-content: center;
  font-weight: 900;
  font-size: 1.1rem;
  margin: 2px 0;
  cursor: pointer;
  transition: transform 0.1s ease;
}

.parking-spot:active {
  transform: scale(0.95);
}

.is-free {
  background-color: #66BB6A;
  color: white;
}

.is-occupied {
  background-color: #EF5350;
  color: white;
}
</style>