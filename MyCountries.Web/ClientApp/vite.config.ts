import { defineConfig } from "vite";
import vue from "@vitejs/plugin-vue";
import VueRouter from "vue-router/vite";

export default defineConfig({
  // VueRouter must come before vue(): it generates routes from src/pages
  plugins: [VueRouter({ routesFolder: "src/pages" }), vue()],
  build: {
    outDir: "../wwwroot",
    emptyOutDir: true
  },
  server: {
    port: 5173,
    proxy: {
      "/api": { target: "https://localhost:5001", secure: false }
    }
  }
});
