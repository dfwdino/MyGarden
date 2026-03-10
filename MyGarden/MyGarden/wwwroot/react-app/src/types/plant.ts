/**
 * Mirrors MyGarden.Domain.Entities.PlantType
 * Switching to an API later only requires changing plantService.ts
 */
export interface PlantType {
  id: string;           // Guid
  name: string;
  description: string;
}

/**
 * Mirrors MyGarden.Domain.Entities.Plant
 * Dates are ISO 8601 strings (YYYY-MM-DD) to match DateOnly serialization
 */
export interface Plant {
  id: string;                       // Guid
  name: string;
  plantTypeId: string;              // Guid
  plantTypeName?: string;           // Resolved by service layer
  zone: string;
  plantedDate: string | null;       // ISO date e.g. "2025-03-01"
  expectedHarvestDate: string | null;
  waterFrequencyDays: number;
  notes: string;
  isActive: boolean;
}

/**
 * Mirrors MyGarden.Domain.Entities.WateringLog
 */
export interface WateringLog {
  id: string;           // Guid
  plantId: string;      // Guid
  plantName?: string;   // Resolved by service layer
  wateredDate: string;  // ISO date e.g. "2025-03-15"
  notes: string;
}
