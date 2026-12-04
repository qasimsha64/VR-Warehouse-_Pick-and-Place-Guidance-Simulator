import pandas as pd
import matplotlib.pyplot as plt
import seaborn as sns

# 1. CSV load karein
csv_path = "WarehouseLog.csv"
df = pd.read_csv(csv_path)

print("Total logged rows:", len(df))
print("Total run duration (s):", df["timestamp_s"].max())
print("Minimum obstacle distance (m):", df["nearest_obstacle_m"].min())
print("\nTask stage counts:")
print(df["task_stage"].value_counts())

sns.set_theme(style="whitegrid")

# 2. Trajectory & Safety Plot (X vs Z)
plt.figure(figsize=(8, 6))
plt.plot(df["pos_x"], df["pos_z"], marker="o", markersize=3, linewidth=1.5, label="Robot Path")
plt.scatter(df["pos_x"].iloc[0], df["pos_z"].iloc[0], color="green", s=80, label="Start", zorder=5)
plt.scatter(df["pos_x"].iloc[-1], df["pos_z"].iloc[-1], color="red", s=80, label="End", zorder=5)

danger_df = df[df["safety_status"].str.contains("DANGER", na=False)]
if not danger_df.empty:
    plt.scatter(danger_df["pos_x"], danger_df["pos_z"], color="orange", s=35, label="Near Obstacle", zorder=6)

plt.title("Warehouse Robot Trajectory (X-Z)")
plt.xlabel("Position X (m)")
plt.ylabel("Position Z (m)")
plt.legend()
plt.axis("equal")
plt.tight_layout()
plt.savefig("warehouse_trajectory.png", dpi=200)
plt.close()

# 3. Obstacle Distance Over Time
plt.figure(figsize=(8, 4))
plt.plot(df["timestamp_s"], df["nearest_obstacle_m"], color="blue", linewidth=1.5)
plt.title("Nearest Obstacle Distance Over Time")
plt.xlabel("Time (s)")
plt.ylabel("Distance (m)")
plt.tight_layout()
plt.savefig("obstacle_distance_timeline.png", dpi=200)
plt.close()

print("\nSaved charts: warehouse_trajectory.png and obstacle_distance_timeline.png")
