


#include <string>
#include <vector>
#include <iostream>

std::string likes(const std::vector<std::string>& names)
{
	//std::string res = NULL;
	//for (int i = 0; i < names.size(); i++) {
	//	res += names[i] + "and";
	//}if (res+ NULL)
	//	res = "no one likes this";
	//else
	//	res += "like this";
	//return res; // Do your magic!
	//}

    if (names.empty()) return "no one likes this";
    if (names.size() == 1) return names[0] + " likes this";
    if (names.size() == 2) return names[0] + " and " + names[1] + " like this";
    if (names.size() == 3) return names[0] + ", " + names[1] + " and " + names[2] + " like this";
    return names[0] + ", " + names[1] + " and " + std::to_string(names.size() - 2) + " others like this";
}
int main() {

	//int a[5] = {1,2,3};
	/*std::vector<int> a = {1,2,4};
	int i = 0;
	std::cout << a.size()<<std::endl;
	while (a.size() != 0) {
		
		std::cout << a[i] << std::endl;
		i++;
	}*/
	likes({ "ropart" });
}