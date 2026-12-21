from collections import deque

with open("inputs/day21.txt") as f:
  inp = f.read().splitlines()

start = None
for r, row in enumerate(inp):
  for c, elem in enumerate(row):
    if elem == 'S':
      start = (r, c)
      break

# Part 1
q = deque([(start, 0)])
visited = { (start, 0) }
target = 64
while q:
  (r, c), d = q.popleft()
  if d == target:
    continue
  for nr, nc in [(r, c - 1), (r, c + 1), (r - 1, c), (r + 1, c)]:
    node = ((nr, nc), d + 1)
    if (0 <= nr < len(inp) and 0 <= nc < len(inp[0])
        and inp[nr][nc] != '#' and node not in visited):
      visited.add(node)
      q.append(node)
print(len([n for n, d in visited if d == target]))
