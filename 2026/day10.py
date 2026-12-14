from collections import deque, defaultdict
import heapq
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

# Part 2
def a_star(robots, shelters, paths):
  # Find the distance from each cell to its nearest shelter
  dist_to_shelter = dict()
  for shelter in shelters:
    q, visited, dists = deque([shelter]), { shelter }, { shelter: 0 }
    while q:
      curr = q.popleft()
      for dr, dc in [(0, 1), (0, -1), (1, 0), (-1, 0)]:
        pos = curr[0] + dr, curr[1] + dc
        if pos not in visited and pos in paths:
          visited.add(pos)
          dists[pos] = dists[curr] + 1
          q.append(pos)
    dist_to_shelter |= dists
  # Use the maximum distance to the shelter as the heuristic for A*
  def heuristic(node):
    return max(dist_to_shelter[r] for r in node)
  # A*
  start, end = frozenset(robots), frozenset(shelters)
  open_list = []
  heapq.heappush(open_list, (0, start))

  g_score = defaultdict(lambda: math.inf)
  g_score[start] = 0
  f_score = defaultdict(lambda: math.inf)
  f_score[start] = heuristic(start)

  while open_list:
    f_curr, curr = heapq.heappop(open_list)
    if curr == end: return g_score[curr]

    if f_curr > f_score[curr]: continue

    for dr, dc in [(0, 1), (0, -1), (1, 0), (-1, 0)]:
      tmp = set()
      for r, c in curr:
        if (r + dr, c + dc) in paths:
          tmp.add((r + dr, c + dc))
        else: tmp.add((r, c))
      neighbour = frozenset(tmp)
      if neighbour != curr:
        g_new = g_score[curr] + 1
        if g_new < g_score[neighbour]:
          g_score[neighbour] = g_new
          f_new = g_new + heuristic(neighbour)
          f_score[neighbour] = f_new
          heapq.heappush(open_list, (f_new, neighbour))
  
print(math.prod(a_star(r, s, p) for r, s, p in regions))