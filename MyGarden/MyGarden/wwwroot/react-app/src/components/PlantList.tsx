import { useEffect, useState } from 'react';
import type { Plant } from '../types/plant';
import { deletePlant, getPlants } from '../services/plantService';

interface PlantListProps {
  /** Increment this to force the list to re-read from localStorage. */
  refreshTrigger?: number;
  onEdit?: (plant: Plant) => void;
}

/** Displays all plants stored in localStorage. */
export function PlantList({ refreshTrigger, onEdit }: PlantListProps) {
  const [plants, setPlants] = useState<Plant[]>([]);

  useEffect(() => {
    setPlants(getPlants());
  }, [refreshTrigger]);

  function handleDelete(id: string) {
    if (!confirm('Delete this plant?')) return;
    deletePlant(id);
    setPlants(getPlants());
  }

  if (plants.length === 0) {
    return (
      <div className="alert alert-info d-flex align-items-center gap-2">
        <i className="bi bi-info-circle" />
        No plants yet — add your first one above!
      </div>
    );
  }

  return (
    <div className="card">
      <div className="card-header fw-semibold">All Plants ({plants.length})</div>
      <div className="table-responsive">
        <table className="table table-hover mb-0">
          <thead className="table-light">
            <tr>
              <th>Name</th>
              <th>Zone</th>
              <th>Planted</th>
              <th>Water Every</th>
              <th>Active</th>
              <th>Actions</th>
            </tr>
          </thead>
          <tbody>
            {plants.map((plant) => (
              <tr key={plant.id}>
                <td className="fw-semibold">{plant.name}</td>
                <td>{plant.zone || '—'}</td>
                <td>{plant.plantedDate ?? '—'}</td>
                <td>
                  <span className="badge bg-info bg-opacity-75 text-dark">
                    <i className="bi bi-droplet me-1" />
                    {plant.waterFrequencyDays} days
                  </span>
                </td>
                <td>
                  {plant.isActive ? (
                    <i className="bi bi-check-circle-fill text-success" title="Active" />
                  ) : (
                    <i className="bi bi-x-circle text-muted" title="Inactive" />
                  )}
                </td>
                <td>
                  {onEdit && (
                    <button
                      className="btn btn-sm btn-outline-primary me-2"
                      onClick={() => onEdit(plant)}
                    >
                      Edit
                    </button>
                  )}
                  <button
                    className="btn btn-sm btn-outline-danger"
                    onClick={() => handleDelete(plant.id)}
                  >
                    Delete
                  </button>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </div>
  );
}
