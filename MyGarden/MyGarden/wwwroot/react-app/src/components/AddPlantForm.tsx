import { useState } from 'react';
import { addPlant } from '../services/plantService';

interface AddPlantFormProps {
  onPlantAdded?: () => void;
}

/** Form for adding a new plant to localStorage. */
export function AddPlantForm({ onPlantAdded }: AddPlantFormProps) {
  const [name, setName] = useState('');
  const [zone, setZone] = useState('');
  const [plantedDate, setPlantedDate] = useState('');
  const [expectedHarvestDate, setExpectedHarvestDate] = useState('');
  const [waterFrequencyDays, setWaterFrequencyDays] = useState(3);
  const [notes, setNotes] = useState('');
  const [success, setSuccess] = useState(false);

  function handleSubmit(e: React.FormEvent) {
    e.preventDefault();

    addPlant({
      name,
      plantTypeId: '',
      zone,
      plantedDate: plantedDate || null,
      expectedHarvestDate: expectedHarvestDate || null,
      waterFrequencyDays,
      notes,
      isActive: true,
    });

    // Reset form
    setName('');
    setZone('');
    setPlantedDate('');
    setExpectedHarvestDate('');
    setWaterFrequencyDays(3);
    setNotes('');
    setSuccess(true);
    setTimeout(() => setSuccess(false), 3000);
    onPlantAdded?.();
  }

  return (
    <div className="card mb-4 border-success border-opacity-25">
      <div className="card-header bg-success bg-opacity-10">
        <h5 className="mb-0">
          <i className="bi bi-plus-circle text-success me-2" />
          Add New Plant
        </h5>
      </div>
      <div className="card-body">
        <form onSubmit={handleSubmit}>
          <div className="row g-3">
            <div className="col-md-6">
              <label className="form-label fw-semibold">
                Plant Name <span className="text-danger">*</span>
              </label>
              <input
                type="text"
                className="form-control"
                value={name}
                onChange={(e) => setName(e.target.value)}
                placeholder="e.g., Cherry Tomato"
                required
              />
            </div>

            <div className="col-md-6">
              <label className="form-label fw-semibold">Zone</label>
              <input
                type="text"
                className="form-control"
                value={zone}
                onChange={(e) => setZone(e.target.value)}
                placeholder="e.g., Zone 7b"
              />
            </div>

            <div className="col-md-4">
              <label className="form-label fw-semibold">Planted Date</label>
              <input
                type="date"
                className="form-control"
                value={plantedDate}
                onChange={(e) => setPlantedDate(e.target.value)}
              />
            </div>

            <div className="col-md-4">
              <label className="form-label fw-semibold">Expected Harvest</label>
              <input
                type="date"
                className="form-control"
                value={expectedHarvestDate}
                onChange={(e) => setExpectedHarvestDate(e.target.value)}
              />
            </div>

            <div className="col-md-4">
              <label className="form-label fw-semibold">Water Every (days)</label>
              <input
                type="number"
                className="form-control"
                value={waterFrequencyDays}
                onChange={(e) => setWaterFrequencyDays(Number(e.target.value))}
                min="1"
                max="365"
              />
            </div>

            <div className="col-12">
              <label className="form-label fw-semibold">Notes</label>
              <textarea
                className="form-control"
                value={notes}
                onChange={(e) => setNotes(e.target.value)}
                rows={2}
                placeholder="Optional notes..."
              />
            </div>
          </div>

          <div className="mt-3 d-flex align-items-center gap-3">
            <button type="submit" className="btn btn-success">
              <i className="bi bi-plus-lg me-1" />
              Add Plant
            </button>
            {success && (
              <span className="text-success fw-semibold">
                <i className="bi bi-check-circle me-1" />
                Plant added!
              </span>
            )}
          </div>
        </form>
      </div>
    </div>
  );
}
