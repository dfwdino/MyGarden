/**
 * plantService.ts — all data access lives here.
 * Currently backed by localStorage. To switch to an API, replace each
 * function body with a fetch() call and nothing else in the app changes.
 */

import type { Plant, PlantType, WateringLog } from '../types/plant';

const KEYS = {
  plants: 'myGarden_plants',
  plantTypes: 'myGarden_plantTypes',
  wateringLogs: 'myGarden_wateringLogs',
} as const;

// ─── Generic helpers ──────────────────────────────────────────────────────────

function load<T>(key: string): T[] {
  const raw = localStorage.getItem(key);
  return raw ? (JSON.parse(raw) as T[]) : [];
}

function save<T>(key: string, data: T[]): void {
  localStorage.setItem(key, JSON.stringify(data));
}

// ─── Plants ───────────────────────────────────────────────────────────────────

/** Returns all plants from localStorage. */
export function getPlants(): Plant[] {
  return load<Plant>(KEYS.plants);
}

/** Persists a new plant with a generated id. Returns the created plant. */
export function addPlant(plant: Omit<Plant, 'id'>): Plant {
  const plants = getPlants();
  const newPlant: Plant = { ...plant, id: crypto.randomUUID() };
  plants.push(newPlant);
  save(KEYS.plants, plants);
  return newPlant;
}

/** Replaces the plant matching plant.id. No-op if not found. */
export function updatePlant(plant: Plant): void {
  const plants = getPlants();
  const idx = plants.findIndex((p) => p.id === plant.id);
  if (idx >= 0) {
    plants[idx] = plant;
    save(KEYS.plants, plants);
  }
}

/** Removes the plant with the given id. No-op if not found. */
export function deletePlant(id: string): void {
  save(KEYS.plants, getPlants().filter((p) => p.id !== id));
}

// ─── Plant Types ──────────────────────────────────────────────────────────────

/** Returns all plant types from localStorage. */
export function getPlantTypes(): PlantType[] {
  return load<PlantType>(KEYS.plantTypes);
}

/** Persists a new plant type with a generated id. Returns the created type. */
export function addPlantType(type: Omit<PlantType, 'id'>): PlantType {
  const types = getPlantTypes();
  const newType: PlantType = { ...type, id: crypto.randomUUID() };
  types.push(newType);
  save(KEYS.plantTypes, types);
  return newType;
}

// ─── Watering Logs ────────────────────────────────────────────────────────────

/** Returns all watering logs, or filtered by plantId if provided. */
export function getWateringLogs(plantId?: string): WateringLog[] {
  const logs = load<WateringLog>(KEYS.wateringLogs);
  return plantId ? logs.filter((l) => l.plantId === plantId) : logs;
}

/** Persists a new watering log with a generated id. Returns the created log. */
export function addWateringLog(log: Omit<WateringLog, 'id'>): WateringLog {
  const logs = load<WateringLog>(KEYS.wateringLogs);
  const newLog: WateringLog = { ...log, id: crypto.randomUUID() };
  logs.push(newLog);
  save(KEYS.wateringLogs, logs);
  return newLog;
}

/** Replaces the log matching log.id. No-op if not found. */
export function updateWateringLog(log: WateringLog): void {
  const logs = load<WateringLog>(KEYS.wateringLogs);
  const idx = logs.findIndex((l) => l.id === log.id);
  if (idx >= 0) {
    logs[idx] = log;
    save(KEYS.wateringLogs, logs);
  }
}

/** Removes the watering log with the given id. No-op if not found. */
export function deleteWateringLog(id: string): void {
  save(KEYS.wateringLogs, load<WateringLog>(KEYS.wateringLogs).filter((l) => l.id !== id));
}
