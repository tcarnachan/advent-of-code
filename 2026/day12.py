from collections import deque
from enum import Enum
from itertools import product
import networkx as nx
from typing import NamedTuple

rooms: dict[str, list, list] = dict()
with open("res/day12.txt") as f:
  for room in f.read().split("\n\n\n"):
    name, recursive, normal = room.split("\n\n")
    rooms[room[6]] = (recursive.split(), normal.split())

ROOM_SIZE = len(next(iter(rooms.values()))[0])
room_mid = ROOM_SIZE // 2

class Side(Enum):
  UP = 0
  LEFT = 1
  DOWN = 2
  RIGHT = 3

side_to_coord = {
  Side.UP: (0, room_mid), Side.LEFT: (room_mid, 0),
  Side.DOWN: (ROOM_SIZE - 1, room_mid), Side.RIGHT: (room_mid, ROOM_SIZE - 1),
}

side_to_dir = { Side.UP: (-1, 0), Side.LEFT: (0, -1),
               Side.DOWN: (1, 0), Side.RIGHT: (0, 1) }

"""
First get a lookup for all distances for each mundane grid
"""
def bfs(grid, start, end):
  q, visited, dists = deque([start]), { start }, { start: 0 }

  while q:
    curr = q.popleft()
    if curr == end:
      return dists[curr]

    for dr, dc in [(0, 1), (0, -1), (1, 0), (-1, 0)]:
      r, c = curr[0] + dr, curr[1] + dc
      if (0 <= r < ROOM_SIZE and 0 <= c < ROOM_SIZE
          and (r, c) not in visited and grid[r][c] == '.'):
        visited.add((r, c))
        dists[(r, c)] = dists[curr] + 1
        q.append((r, c))

  return -1

class RoomIndex(NamedTuple):
  room: str
  layer: int

class Entrance(NamedTuple):
  side: Side
  index: int

class Path(NamedTuple):
  start: Entrance
  end: Entrance
  dist: int

dists: dict[RoomIndex, list[Path]] = dict()
for room, (_, grid) in rooms.items():
  tmp: list[Path] = []
  for (start, end) in product(Side, Side):
    if start != end:
      dist = bfs(grid, side_to_coord[start], side_to_coord[end])
      if dist > 0:
        tmp.append(Path(Entrance(start, 0), Entrance(end, 0), dist))
  dists[RoomIndex(room, 0)] = tmp

"""
Then handle recursive grids
"""
def populate_dists(room, layer):
  room_grid = rooms[room][0]
  G = nx.DiGraph()
  mul = ROOM_SIZE ** (layer - 1)

  edges = []
  entrances = dict()
  for r, c in product(range(ROOM_SIZE), range(ROOM_SIZE)):
    subroom = room_grid[r][c]
    tr, tc = 2 * r + 1, 2 * c + 1
    for start, end, dist in dists[RoomIndex(subroom, layer - 1)]:
      s_dr, s_dc = side_to_dir[start.side]
      node1 = f"{tr + s_dr},{tc + s_dc};{start.index}"
      e_dr, e_dc = side_to_dir[end.side]
      node2 = f"{tr + e_dr},{tc + e_dc};{end.index}"
      edges.append((node1, node2, dist + 1))
      # Add any entrances
      for s, n in [(start, node1), (end, node2)]:
        if r == 0 and s.side == Side.UP:
          entrances[s.side, mul * c + s.index] = n
        if r == ROOM_SIZE - 1 and s.side == Side.DOWN:
          entrances[s.side, mul * c + s.index] = n
        if c == 0 and s.side == Side.LEFT:
          entrances[s.side, mul * r + s.index] = n
        if c == ROOM_SIZE - 1 and s.side == Side.RIGHT:
          entrances[s.side, mul * r + s.index] = n

  G.add_weighted_edges_from(edges)

  tmp: list[Path] = []
  for (side, n), node in entrances.items():
    if node in G:
      reachable = nx.single_source_dijkstra_path_length(G, node, weight="weight")
      tmp.extend([
        Path(Entrance(side, n), Entrance(other_side, other_n), reachable[other_node] - 1)
        for (other_side, other_n), other_node in entrances.items()
        if other_node in reachable and not (side == other_side and n == other_n)
      ])
  dists[RoomIndex(room, layer)] = tmp

for layer in range(1, 10):
  for room in rooms:
    populate_dists(room, layer)

for (start_dir, _), (end_dir, _), dist in dists.get(('T', 9), []):
  if start_dir == Side.LEFT and end_dir == Side.RIGHT:
    print(dist)