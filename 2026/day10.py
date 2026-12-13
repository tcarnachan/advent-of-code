from collections import deque
from itertools import product, combinations
import math

# Parse and validate input
def all_isolated(robots, region):
  walls = [col for col in range(len(region[0]))
           if all(row[col] == '#' for row in region)]
  for left, right in combinations((col for _, col in robots), 2):
    if left > right: left, right = right, left
    if not any(left < wall < right for wall in walls):
      return False
  return True

regions = []
with open("res/day10.txt") as f:
  for region in (r.splitlines() for r in f.read().split("\n\n")):
    robots, shelters, paths = set(), set(), set()

    for r, c in product(range(len(region)), range(len(region[0]))):
      match region[r][c]:
        case '#': continue
        case '@': robots.add((r, c))
        case 'S': shelters.add((r, c))
      paths.add((r, c))
    regions.append((robots, shelters, paths))

    # Use the properties of the input to make the problem easier
    assert(all_isolated(robots, region))

# Part 1
def bfs(start, ends, paths):
  q, visited, dists = deque([start]), { start }, { start: 0 }

  while q:
    curr = q.popleft()
    if curr in ends: return dists[curr]

    for dr, dc in [(0, 1), (0, -1), (1, 0), (-1, 0)]:
      pos = curr[0] + dr, curr[1] + dc
      if pos not in visited and pos in paths:
        visited.add(pos)
        dists[pos] = dists[curr] + 1
        q.append(pos)

print(math.prod(sum(bfs(r, s, p) for r in robots) for robots, s, p in regions))