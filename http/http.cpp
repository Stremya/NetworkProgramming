#include <iostream>
#include <string>
#include <cstring>
#include <sys/types.h>
#include <sys/socket.h>
#include <netdb.h>
#include <unistd.h>

int main() {
    const char* host = "example.com";
    const char* port = "80"; 

    addrinfo hints{};
    hints.ai_family = AF_UNSPEC;     
    hints.ai_socktype = SOCK_STREAM; 

    addrinfo* res = nullptr;
    if (getaddrinfo(host, port, &hints, &res) != 0) {
        std::cerr << "getaddrinfo failed\n";
        return 1;
    }

    int sock = socket(res->ai_family, res->ai_socktype, res->ai_protocol);
    if (sock < 0) {
        std::cerr << "socket creation failed\n";
        freeaddrinfo(res);
        return 1;
    }

    if (connect(sock, res->ai_addr, res->ai_addrlen) != 0) {
        std::cerr << "connection failed\n";
        close(sock);
        freeaddrinfo(res);
        return 1;
    }
    freeaddrinfo(res); 

    std::string request =
        "GET / HTTP/1.1\r\n"           
        "Host: example.com\r\n"        
        "Connection: close\r\n"        
        "\r\n";                        

    send(sock, request.c_str(), request.size(), 0);
    std::cout << "--- Запрос отправлен ---\n";

    std::string response;
    char buf[4096];
    int n;
    while ((n = recv(sock, buf, sizeof(buf), 0)) > 0) {
        response.append(buf, n);
    }
    close(sock);

    size_t headerEndPos = response.find("\r\n\r\n");

    if (headerEndPos == std::string::npos) {
        std::cerr << "Invalid HTTP response format\n";
        return 1;
    }

    std::string headersPart = response.substr(0, headerEndPos);
    std::string bodyPart = response.substr(headerEndPos + 4);

    // Разделяем заголовки на строки
    std::vector<std::string> lines;
    size_t start = 0;
    size_t end = headersPart.find("\r\n");
    while (end != std::string::npos) {
        lines.push_back(headersPart.substr(start, end - start));
        start = end + 2;
        end = headersPart.find("\r\n", start);
    }
    if (start < headersPart.length()) {
        lines.push_back(headersPart.substr(start));
    }

    if (!lines.empty()) {
        std::cout << "[Статус-строка]: " << lines[0] << "\n";
        std::cout << "[Заголовки]:\n";
        for (size_t i = 1; i < lines.size(); ++i) {
            std::cout << "  " << lines[i] << "\n";
        }
    }

    std::cout << "\n[Тело ответа]:\n" << bodyPart << "\n";

    return 0;
}