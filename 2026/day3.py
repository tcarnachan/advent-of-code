from itertools import combinations

with open("res/day3.txt") as f:
  rows = f.read().splitlines()

# Part 1
num_rows = len(rows)
squares = 0
for row_ix, row in enumerate(rows):
  num_cols = len(row)
  for col_ix, elem in enumerate(row):
    if elem == "#": # Treat this as the top-left corner
      for side_length in range(1, min(num_rows - row_ix, num_cols - col_ix)):
        if rows[row_ix + side_length][col_ix] == '#' \
          and rows[row_ix][col_ix + side_length] == '#' \
          and rows[row_ix + side_length][col_ix + side_length] == '#':
          squares += 1
print(squares)

# Part 2
trees = set()
for row_ix, row in enumerate(rows):
  for col_ix, elem in enumerate(row):
    if elem == '#':
      trees.add((row_ix, col_ix))

squares = 0
# Treat all pairs of points as possible diagonals
for (row1, col1), (row2, col2) in combinations(trees, 2):
  # Find the opposite diagonal
  half_dr = (row2 - row1) / 2
  half_dc = (col2 - col1) / 2

  mid_r = row1 + half_dr
  mid_c = col1 + half_dc

  c1 = (mid_r - half_dc, mid_c + half_dr)
  c2 = (mid_r + half_dc, mid_c - half_dr)

  # Check if it is valid
  if c1 in trees and c2 in trees:
    squares += 1

# Double counted the diagonals
print(squares // 2)