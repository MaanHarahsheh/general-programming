#include <iostream>
#include <string>
int main() {
	int count;
	std::cin >> count;
	while (count--) {
		std::string orgnal;
		std::cin >> orgnal;


		if (orgnal.size() > 10) {
			std::cout << orgnal[0] << orgnal.size() - 2 << orgnal[orgnal.size() - 1] << std::endl;
		}
		else
			std::cout << orgnal << std::endl;
	}


	return 0;
}
//anothe slotion
//#include <iostream>
//
//int main() {
//	int scores[3];
//
//	for (int i = 0; i < 3; i++) {
//
//		std::cin >> scores[i];
//	}
//	for (int i = 0; i < 2; i++) {
//		if (scores[i] < scores[i + 1]) {
//			int temp = scores[i];
//			scores[i] = scores[i + 1];
//			scores[i + 1] = temp;
//			std::cout << i << "i  " << temp << scores[i] << scores[i + 1] << std::endl;
//		}
//
//	}
//	std::cout << scores[0] << scores[1] << scores[2];
	/*if ((scores[0] - scores[2]) < 10)
		std::cout << "check again";
	else
		std::cout <<"final "<< scores[1];
	return 0;*/
//}
