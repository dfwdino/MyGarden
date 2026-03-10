import { useState } from 'react';
import { AddPlantForm } from './components/AddPlantForm';
import { PlantList } from './components/PlantList';

function App() {
  const [refreshTrigger, setRefreshTrigger] = useState(0);

  function handlePlantAdded() {
    setRefreshTrigger((prev) => prev + 1);
  }

  return (
    <div className="container py-4">
      <header className="mb-4">
        <h1>
          <i className="bi bi-flower1 text-success me-2" />
          MyGarden
        </h1>
        <p className="text-muted">Track your plants, watering schedules, and harvests.</p>
      </header>

      <AddPlantForm onPlantAdded={handlePlantAdded} />

      <h2 className="mb-3">My Plants</h2>
      <PlantList refreshTrigger={refreshTrigger} />
    </div>
  );
}

export default App;
