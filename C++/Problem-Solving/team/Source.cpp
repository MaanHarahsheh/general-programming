#include<iostream>

//int main() {
//	int n;
//	std::cin >> n;
//
//	int count = 0;
//
//	while (n--) {
//		std::cout << "while body" << std::endl;
//		int a=0;
//		for (int i = 0; i < 3; i++) {
//			int s;
//			std::cout << "for body" << std::endl;
//			std::cin >> s;
//			a += s;
//			
//
//		}
//
//		if (a >= 2) {
//			count++;
//			std::cout << "if body" << std::endl;
//		}
//		
//		
//	}
//
//	std::cout << count<< "  cout body" << std::endl;;
//	return 0;
//}

int main() {
	int n;
	std::cin >> n;

	int count = 0;

	while (n--) {
		int a, b, c;
		std::cin >> a >> b >> c;
		if (a + b + c >= 2) {
			count++;
		}

	}
	std::cout << count;

	return 0;
}