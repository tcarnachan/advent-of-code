from collections import defaultdict

"""
Load input
"""
with open("res/day6.txt") as f:
  connected = defaultdict(set)
  for line in f.readlines():
    l1, tail = line.split("-")
    lights = [int(l) for l in tail.split(",")]
    connected[int(l1)].update(lights)
    for l in lights:
      connected[l].add(int(l1))

"""
Populate grid
"""
corners, edges, inside = [], [], []
for k, v in connected.items():
  if len(v) == 2: corners.append(k)
  elif len(v) == 3: edges.append(k)
  else: inside.append(k)

length = len(edges) // 4 + 2

grid = [list('-' * length) for _ in range(length)]

placed = set()
def populate_top_edge():
  curr = grid[0][0]
  for i in range(0, length):
    grid[0][i] = curr
    placed.add(curr)
    targets = corners if i == length - 2 else edges
    matches = [e for e in connected[curr] if e not in placed and e in targets]
    if len(matches) > 0: curr = matches[0]

# WLOG, arbitrarily place corner in top-left
grid[0][0] = corners[0]
placed.add(corners[0])
# Populate top edge
populate_top_edge()
# Populate left edge
def transpose_grid():
  for x in range(length):
    for y in range(x + 1, length):
      grid[x][y], grid[y][x] = grid[y][x], grid[x][y]
transpose_grid()
populate_top_edge()
transpose_grid()

# Populate the rest
for row in range(1, length):
  for col in range(1, length):
    up = grid[row - 1][col]
    left = grid[row][col - 1]
    possible = connected[up].intersection(connected[left]) - placed
    grid[row][col] = possible.pop()
    placed.add(grid[row][col])

"""
Solve part 2
"""
expected = {
  1: (47, 30),
  2: (29, 59),
  3: (56, 35),
}
goal = 2026
targets = list(expected.keys()) + [goal]

coords = dict()
for row_ix, row in enumerate(grid):
  for col_ix, elem in enumerate(row):
    if elem in targets:
      # Translate so that the centre is at (0, 0)
      coords[elem] = (row_ix - length // 2, col_ix - length // 2)

# Symmetries of the grid, pretending that the coords
# are (x, y) instead of (row, col)
transformations = [
  # Identity
  lambda x, y: (x, y),
  # Reflect across x-axis
  lambda x, y: (x, -y),
  # Reflect across y-axis
  lambda x, y: (-x, y),
  # Reflect across y=x
  lambda x, y: (y, x),
  # Reflect across y=-x
  lambda x, y: (-y, -x),
  # Rotate clockwise about the origin
  lambda x, y: (y, -x),
  # Rotate counter clockwise about the origin
  lambda x, y: (-y, x),
  # Rotate 180 degrees about the origin
  lambda x, y: (-x, -y),
]

# Test transformations until we find the solution
for t in transformations:
  trans_coords = { k: t(*v) for k, v in coords.items() }
  # Get translation from id 1
  delta = [c1 - c2 for c1, c2 in zip(expected[1], trans_coords[1])]
  # Verify this transformation
  valid = True
  for light, val in expected.items():
    if tuple(c1 + c2 for c1, c2 in zip(trans_coords[light], delta)) != val:
      valid = False
      break
  if valid:
    (r, c) = (c1 + c2 for c1, c2 in zip(trans_coords[goal], delta))
    print(f"{r},{c}")