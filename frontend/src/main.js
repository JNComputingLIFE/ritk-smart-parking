import { createApp } from 'vue';
import App from './App.vue';

import 'vuetify/styles'; // global CSS for Vuetify
import { createVuetify } from 'vuetify';
import * as components from 'vuetify/components';
import * as directives from 'vuetify/directives';

// optional: define global defaults
const vuetify = createVuetify({
    components,
    directives,
    defaults: {},
});

createApp(App).use(vuetify).mount('#app');