import { useState, useEffect } from "react";

const API_URL = "http://localhost:5000/api/equipment"; // check your backend's console output / launchSettings.json for the exact port

function App() {
  const [equipment, setEquipment] = useState([]);
  const [name, setName] = useState("");
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);

  // Fetch all equipment on load
  useEffect(() => {
    fetchEquipment();
  }, []);

  const fetchEquipment = async () => {
    try {
      setLoading(true);
      const res = await fetch(API_URL);
      if (!res.ok) throw new Error("Failed to fetch equipment");
      const data = await res.json();
      setEquipment(data);
      setError(null);
    } catch (err) {
      setError(err.message);
    } finally {
      setLoading(false);
    }
  };

  const addEquipment = async (e) => {
    e.preventDefault();
    if (!name.trim()) return;

    try {
      const res = await fetch(API_URL, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ name, status: "Idle" }),
      });
      if (!res.ok) throw new Error("Failed to add equipment");
      setName("");
      fetchEquipment(); // refresh list
    } catch (err) {
      setError(err.message);
    }
  };

  const updateStatus = async (item, newStatus) => {
    try {
      const res = await fetch(`${API_URL}/${item.id}`, {
        method: "PUT",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ ...item, status: newStatus }),
      });
      if (!res.ok) throw new Error("Failed to update status");
      fetchEquipment();
    } catch (err) {
      setError(err.message);
    }
  };

  const deleteEquipment = async (id) => {
    try {
      const res = await fetch(`${API_URL}/${id}`, { method: "DELETE" });
      if (!res.ok) throw new Error("Failed to delete equipment");
      fetchEquipment();
    } catch (err) {
      setError(err.message);
    }
  };

  return (
    <div style={{ maxWidth: 600, margin: "40px auto", fontFamily: "sans-serif" }}>
      <h1>Equipment Inventory Tracker</h1>

      <form onSubmit={addEquipment} style={{ marginBottom: 20 }}>
        <input
          type="text"
          placeholder="New equipment name"
          value={name}
          onChange={(e) => setName(e.target.value)}
          style={{ padding: 8, marginRight: 8 }}
        />
        <button type="submit" style={{ padding: 8 }}>Add Equipment</button>
      </form>

      {error && <p style={{ color: "red" }}>Error: {error}</p>}
      {loading ? (
        <p>Loading...</p>
      ) : (
        <table width="100%" cellPadding="8" style={{ borderCollapse: "collapse" }}>
          <thead>
            <tr style={{ borderBottom: "2px solid #333", textAlign: "left" }}>
              <th>Name</th>
              <th>Status</th>
              <th>Last Maintenance</th>
              <th>Actions</th>
            </tr>
          </thead>
          <tbody>
            {equipment.map((item) => (
              <tr key={item.id} style={{ borderBottom: "1px solid #ddd" }}>
                <td>{item.name}</td>
                <td>{item.status}</td>
                <td>{new Date(item.lastMaintenance).toLocaleDateString()}</td>
                <td>
                  <select
                    value={item.status}
                    onChange={(e) => updateStatus(item, e.target.value)}
                    style={{ marginRight: 8 }}
                  >
                    <option>Idle</option>
                    <option>Running</option>
                    <option>Maintenance</option>
                    <option>Fault</option>
                  </select>
                  <button onClick={() => deleteEquipment(item.id)}>Delete</button>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      )}
    </div>
  );
}

export default App;
