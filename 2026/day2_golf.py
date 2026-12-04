from itertools import*
f=lambda i,c=0:sum(((-c+(c:=e))%6)or 6 for e in i)
i=[*map("roygbv".index,open("res/day2.txt").read())]
print(f(i),max(f(sorted(i,key=p.index))for p in permutations(range(6))))