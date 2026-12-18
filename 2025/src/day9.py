with open('res/day9.txt') as f:
    lines = [l.split(',') for l in f.read().splitlines()]

coords = [(int(x), int(y)) for x, y in lines]

# Part 1
def calc_area(coord1, coord2):
    return (abs(coord1[0] - coord2[0]) + 1) * (abs(coord1[1] - coord2[1]) + 1)

rect_areas = []
for i, c1 in enumerate(coords):
    for c2 in coords[i + 1:]:
        rect_areas.append((c1, c2, calc_area(c1, c2)))
rect_areas.sort(key=lambda r: r[2], reverse=True)
print(f"Part 1: {rect_areas[0][2]}")

# Part 2
xs, ys = map(set, zip(*coords))
x_map = { x: i for i, x in enumerate(sorted(xs)) }
y_map = { y: i for i, y in enumerate(sorted(ys)) }

# Get all the mapped coordinates on the edges
edges = set()
for c1, c2 in zip(coords, coords[1:] + [coords[0]]):
    x1, x2 = x_map[c1[0]], x_map[c2[0]]
    for x in range(min(x1, x2), max(x1, x2) + 1):
        y1, y2 = y_map[c1[1]], y_map[c2[1]]
        edges.update((x, y) for y in range(min(y1, y2), max(y1, y2) + 1))

# Bound outside the shape with padding 1
min_x, max_x = -1, (len(xs) - 1) * 2 + 1
min_y, max_y = -1, (len(ys) - 1) * 2 + 1

# Find all the outside cells
outside = { (-1, -1) }
queue = { (-1, -1) }
while queue:
    curr = queue.pop()
    for dx, dy in [(0, -1), (0, 1), (-1, 0), (1, 0)]:
        pos = curr[0] + dx, curr[1] + dy
        nx, ny = pos
        if (min_x <= nx <= max_x and min_y <= ny <= max_y
            and pos not in outside and pos not in edges):
            outside.add(pos)
            queue.add(pos)

# Now find the first valid rectangle
for c1, c2, area in rect_areas:
    shape_edges = set()
    x1, x2 = x_map[c1[0]], x_map[c2[0]]
    y1, y2 = y_map[c1[1]], y_map[c2[1]]
    for x in [x1, x2]:
        shape_edges.update((x, y) for y in range(min(y1, y2), max(y1, y2) + 1))
    for y in [y1, y2]:
        shape_edges.update((x, y) for x in range(min(x1, x2), max(x1, x2) + 1))
    if len(outside.intersection(shape_edges)) == 0:
        print("Part 2:", area)
        break