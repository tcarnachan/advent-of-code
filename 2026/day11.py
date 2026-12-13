with open("res/day11.txt") as f:
  instrs = f.read().splitlines()

# Part 1
acc = 2026
for instr in instrs:
  lhs, op, rhs, *cond = instr[5:].split()
  cond_sat = True
  if len(cond) > 0:
    _, _, cmp, operand = cond
    cond_sat = acc < int(operand) if cmp == '<' else acc > int(operand)
  if cond_sat:
    if op == '+': acc += int(rhs)
    else: acc = int(lhs) - acc
print(acc)

# Part 2
res_ranges = [(2026, 2026)]
for i, instr in enumerate(instrs[::-1]):
  print(i, len(res_ranges))
  lhs, op, rhs, *cond = instr[5:].split()
  
  # List of tuples, sorted by lower
  comes_from = []
  def insert_comes_from(lower, upper):
    insert_at, inserted = 0, False
    while not inserted and insert_at < len(comes_from):
      if lower < comes_from[insert_at][0]:
        comes_from.insert(insert_at, (lower, upper))
        inserted = True
      insert_at += 1
    if not inserted: comes_from.append((lower, upper))

  for lower, upper in res_ranges:
    if op == '+':
      r_lower, r_upper = lower - int(rhs), upper - int(rhs)
    else:
      r_lower, r_upper = int(lhs) - upper, int(lhs) - lower
    assert(r_lower <= r_upper)

    if len(cond) == 0:
      insert_comes_from(r_lower, r_upper)
      continue
      
    # Need to split ranges
    _, _, cmp, operand = cond
    operand = int(operand)
    
    if cmp == '<':
      # Add the range which passed through unchanged
      if upper >= operand:
        insert_comes_from(max(lower, operand), upper)

      # Now add the range which passed through changed
      if r_lower < operand:
        insert_comes_from(r_lower, min(operand - 1, r_upper))
    else:
      if lower <= operand:
        insert_comes_from(lower, min(operand, upper))
      if r_upper > operand:
        insert_comes_from(max(r_lower, operand + 1), r_upper)
  
  # Merge ranges
  res_ranges = []
  curr = comes_from[0]
  for t_lower, t_upper in comes_from[1:]:
    if t_lower <= curr[1] + 1:
      curr = (curr[0], t_upper)
    else:
      res_ranges.append(curr)
      curr = (t_lower, t_upper)
  res_ranges.append(curr)

print(sum(upper - lower + 1 for lower, upper in res_ranges))