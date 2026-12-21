//include labrirys
#include <iostream>
#include <vector>
#include <string>

int sum(const std::vector<int>& nums) {
	int sum = 0;
	for (int i = 0; i < nums.size(); i++) {
		sum += nums[i];
	}
	return sum;
}

int main() {
	std::vector<int> a = {0,10,-20,30};
	std::cout << "the ansuer is " << a[0] + a[1] + a[2] + a[3]<<std::endl;
	std::cout<<"the ansuer is "<<sum(a);//6
}