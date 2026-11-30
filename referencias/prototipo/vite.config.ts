import { defineConfig } from "vite";
import react from "@vitejs/plugin-react";
import tailwindcss from "@tailwindcss/vite";
export default defineConfig({
  base: process.env.FIGMA_PUBLIC_URL || "/",
  plugins: [react(), tailwindcss()],
  build: { outDir: "dist" },
});
