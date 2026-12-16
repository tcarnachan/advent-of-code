from collections import defaultdict, deque
from enum import IntEnum
import heapq
from itertools import product
import math
from typing import TypeAlias

with open("day20.txt") as f:
  inp = f.read().splitlines()

class Side(IntEnum):
  INSIDE = 0
  OUTSIDE = 1

Vector2: TypeAlias = tuple[int, int]
Portal: TypeAlias = tuple[str, Side]

# Find portals
portals: dict[Vector2, Portal] = dict()
paths: set[Vector2] = set()
adj = [(0, -1), (0, 1), (-1, 0), (1, 0)]

for r, c in product(range(len(inp)), range(len(inp[0]))):
  if inp[r][c] == '.':
    is_portal = False
    for dr, dc in adj:
      nr, nc = r + dr, c + dc
      if inp[nr][nc] not in " .#":
        portal = inp[nr][nc] + inp[nr + dr][nc + dc]
        if dr + dc < 0: portal = portal[::-1]
        side = Side.INSIDE
        if (nr + dr) in [0, len(inp) - 1] or (nc + dc) in [0, len(inp[0]) - 1]:
          side = Side.OUTSIDE
        portals[(r, c)] = (portal, side)
        is_portal = True
        break
    if not is_portal: paths.add((r, c))

# Find all shortest paths between portals that don't use other portals
def bfs(start: Vector2):
  q = deque([start])
  dists = { start: 0 }
  target_dists: dict[Portal, int] = dict()
  visited = { start }

  while q:
    curr = q.popleft()

    for dr, dc in adj:
      node = (curr[0] + dr, curr[1] + dc)
      if node in visited: continue
      if node in portals:
        target_dists[portals[node]] = dists[curr] + 1
      if node in paths:
        dists[node] = dists[curr] + 1
        visited.add(node)
        q.append(node)

  return target_dists

dists_between = { portals[t]: bfs(t) for t in portals }

# Solve part 2
def dijkstra():
  start, end = (('AA', Side.OUTSIDE), 0), (('ZZ', Side.OUTSIDE), 0)

  def get_neighbour(portal: str, layer: int, side: Side):
    # At layer 0, outside portals are walls aside from the end
    if layer == 0:
      if side == Side.OUTSIDE:
        return end if portal == 'ZZ' else None
    # On all other layers, the start and the end act as walls
    elif (portal, side) in [start[0], end[0]]:
      return None
    return ((portal, 1 - side), layer + [1, -1][side])

  q = [(0, start)]
  dists = defaultdict(lambda: math.inf)
  dists[start] = 0

  while q:
    d, curr = heapq.heappop(q)
    if d > dists[curr]: continue
    if curr == end: return dists[curr] - 1

    portal, layer = curr
    for (portal, side), dist in dists_between[portal].items():
      neighbour = get_neighbour(portal, layer, side)
      if neighbour is not None:
        new_dist = dists[curr] + dist + 1
        if new_dist < dists[neighbour]:
          dists[neighbour] = new_dist
          heapq.heappush(q, (new_dist, neighbour))

print(dijkstra())