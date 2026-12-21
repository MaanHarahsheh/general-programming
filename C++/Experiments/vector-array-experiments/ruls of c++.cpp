//include labrirys
#include <iostream>
#include <vector>
#include <string>

int sum(const std::vector<int> &nums) {
	int sum = 0;
	for (int i = 0; i < nums.size(); i++) {
		sum += nums[i];
	}
	return sum;
}

int main() {
	std::vector<int> a[5];
	std::cout << a;
}