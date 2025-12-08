/* generated using openapi-typescript-codegen -- do not edit */
/* istanbul ignore file */
/* tslint:disable */
/* eslint-disable */
import type { QuestionDto } from '../models/QuestionDto';
import type { QuizSessionDto } from '../models/QuizSessionDto';
import type { CancelablePromise } from '../core/CancelablePromise';
import { OpenAPI } from '../core/OpenAPI';
import { request as __request } from '../core/request';
export class QuizService {
    /**
     * @param category
     * @param count
     * @param language
     * @returns QuestionDto Success
     * @throws ApiError
     */
    public static getApiQuizRecent(
        category: string,
        count: number = 10,
        language: string = 'en',
    ): CancelablePromise<Array<QuestionDto>> {
        return __request(OpenAPI, {
            method: 'GET',
            url: '/api/Quiz/recent/{category}',
            path: {
                'category': category,
            },
            query: {
                'count': count,
                'language': language,
            },
            errors: {
                400: `Bad Request`,
            },
        });
    }
    /**
     * @param userId
     * @param category
     * @returns QuizSessionDto Success
     * @throws ApiError
     */
    public static getApiQuizUserSessions(
        userId: string,
        category?: string,
    ): CancelablePromise<Array<QuizSessionDto>> {
        return __request(OpenAPI, {
            method: 'GET',
            url: '/api/Quiz/user/{userId}/sessions',
            path: {
                'userId': userId,
            },
            query: {
                'category': category,
            },
        });
    }
}
